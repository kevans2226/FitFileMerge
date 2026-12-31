using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MergeFitFile;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BrowseBikeFile(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select Bike File",
                AllowMultiple = false
            });

        if (files.Count > 0)
            BikeFileTextBox.Text = files[0].Path.LocalPath;
    }

    private async void BrowseVirtualFiles(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select Virtual Files",
                AllowMultiple = true
            });

        if (files.Count > 0)
            VirtualFilesTextBox.Text = string.Join(
                Environment.NewLine,
                files.Select(file => file.Path.LocalPath));
    }

    private async void BrowseOutput(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Choose Output File"
            });

        if (file != null)
            OutputFileTextBox.Text = file.Path.LocalPath;
    }

    private async void CombineFiles(object? sender, RoutedEventArgs e)
    {
        var virtualFiles = VirtualFilesTextBox.Text?
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList() ?? [];

        if (string.IsNullOrWhiteSpace(BikeFileTextBox.Text) ||
            virtualFiles.Count == 0 ||
            string.IsNullOrWhiteSpace(OutputFileTextBox.Text))
        {
            StatusText.Text = "Please select a bike file, at least one virtual file, and an output file.";
            return;
        }

        try
        {
            CombineFilesButton.IsEnabled = false;
            MergeProgressBar.IsVisible = true;
            ProgressText.IsVisible = true;
            MergeProgressBar.Value = 0;
            ProgressText.Text = "0%";

            var service = new MergeFileService();
            service.ConsoleErrorMessage += (o, message) =>
            {
                Dispatcher.UIThread.Post(() =>
                    StatusText.Text = message + Environment.NewLine + StatusText.Text);
            };
            service.ConsoleMessage += (o, message) =>
            {
                Dispatcher.UIThread.Post(() =>
                    StatusText.Text = message + Environment.NewLine + StatusText.Text);
            };
            service.ProgressChanged += (o, percentage) =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    MergeProgressBar.Value = (double)percentage;
                    ProgressText.Text = $"{decimal.Round(percentage, 0)}%";
                });
            };
            service.ClimbDetected += (o, climb) =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    StatusText.Text =
                        $"Climb: {climb.StartPositionMeters:F0}-{climb.EndPositionMeters:F0} m " +
                        $"(avg {climb.AverageGradePercent:F1}%, max {climb.MaxGradePercent:F1}%)" +
                        Environment.NewLine + StatusText.Text;
                });
            };
            StatusText.Text = ""; 
            var result = await service.MergeFiles(BikeFileTextBox.Text, virtualFiles, OutputFileTextBox.Text);
            
            StatusText.Text += "Files combined successfully.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
        finally
        {
            CombineFilesButton.IsEnabled = true;
            if (MergeProgressBar.Value >= 100)
                ProgressText.Text = "100%";
        }
    }
}