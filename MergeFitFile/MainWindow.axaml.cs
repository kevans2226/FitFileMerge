using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Threading.Tasks;

namespace MergeFitFile;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BrowseFile1(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select File 1",
                AllowMultiple = false
            });

        if (files.Count > 0)
            File1TextBox.Text = files[0].Path.LocalPath;
    }

    private async void BrowseFile2(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select File 2",
                AllowMultiple = false
            });

        if (files.Count > 0)
            File2TextBox.Text = files[0].Path.LocalPath;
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
        if (string.IsNullOrWhiteSpace(File1TextBox.Text) ||
            string.IsNullOrWhiteSpace(File2TextBox.Text) ||
            string.IsNullOrWhiteSpace(OutputFileTextBox.Text))
        {
            StatusText.Text = "Please select all three files.";
            return;
        }

        try
        {
            var service = new MergeFileService();
            service.ConsoleErrorMessage += (o, message) =>
            {
                StatusText.Text = message + Environment.NewLine + StatusText.Text;
                Task.Yield();
            };
            service.ConsoleMessage += (o, message) =>
            {
                StatusText.Text = message + Environment.NewLine + StatusText.Text;
                Task.Yield(); 
            };
            StatusText.Text = ""; 
            var result = await service.MergeFiles(File1TextBox.Text, File2TextBox.Text, OutputFileTextBox.Text); 
            

            StatusText.Text += "Files combined successfully.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }
}