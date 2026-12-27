# Angular Frontend Setup for FitFileModifier

This document describes the new Angular frontend that replaces the static HTML pages.

## Project Structure

```
FitFileModifier/
├── ClientApp/                    # Angular application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/       # Main components (app, upload, fix-wahoo)
│   │   │   ├── services/         # HTTP services (fit-file, activity)
│   │   │   ├── app.routes.ts     # Route configuration
│   │   │   └── app.config.ts     # Application config
│   │   ├── main.ts              # Bootstrap entry point
│   │   └── styles.css           # Global styles
│   ├── angular.json             # Angular build configuration
│   └── proxy.conf.json          # Development proxy for API calls
├── FitFileModifier/              # ASP.NET Core backend
│   ├── wwwroot/                 # Angular build output (served by ASP.NET)
│   ├── Program.cs               # Updated with fallback routing
│   └── FitFileModifier.csproj   # Updated with Angular build target
```

## Development Setup

### Prerequisites
- Node.js 18+ and npm
- .NET 8 SDK
- Angular CLI (installed globally via npm)

### Build and Run

**Option 1: Separate development servers (fast iteration)**

Terminal 1 - Angular dev server:
```bash
cd ClientApp
npm install
ng serve
```
This runs on http://localhost:4200 with proxy to backend API at https://localhost:7118

Terminal 2 - ASP.NET backend:
```bash
dotnet run --project FitFileModifier
```

**Option 2: Build Angular and run with ASP.NET (production-like)**

```bash
# Build Angular app to wwwroot
cd ClientApp
npm install
ng build

# Run ASP.NET backend (serves Angular from wwwroot)
cd ../FitFileModifier
dotnet run
```
Then open https://localhost:7118

## Available Features

### Components

1. **AppComponent** - Root component with navigation
   - Navigation menu for main features
   - Router outlet for page content

2. **UploadComponent** - `/upload`
   - Upload FIT files to the activity database
   - Shows upload status and success/error messages

3. **FixWahooComponent** - `/fix`
   - Fix Wahoo multi-sport FIT files
   - Downloads corrected file automatically

### Services

1. **FitFileService**
   - `fixWahoo()` - Fix Wahoo multi-sport files
   - `downloadFile()` - Helper to download files

2. **ActivityService**
   - `uploadFitFile()` - Upload activity to database
   - `getActivities()` - Fetch user activities
   - `getActivity()` - Get single activity
   - `deleteActivity()` - Delete activity

## API Integration

The Angular app communicates with ASP.NET Core via:

### Development
- Proxy configuration in `proxy.conf.json` routes `/api` calls to backend
- Run `ng serve` while backend runs on https://localhost:7118

### Production
- Angular builds to `wwwroot` folder
- ASP.NET serves static files from `wwwroot`
- API calls go directly to same host

## Build Configuration

### Angular Build Output
- **Development**: `dist/ClientApp/browser/`
- **Production**: Configured to output to `../FitFileModifier/wwwroot`
- Production build includes hashing for caching

### ASP.NET Integration
- `FitFileModifier.csproj` includes build target to run `npm run build`
- Serves Angular as static files via `app.UseStaticFiles()`
- Fallback routing: unknown routes serve `index.html` for Angular routing

## Styling

- Global styles in `src/styles.css`
- Component-scoped styles in respective `.css` files
- Bootstrap-inspired styling with blue theme

## Next Steps

To add more features:

1. **Create new component**:
   ```bash
   ng generate component components/my-feature
   ```

2. **Create service**:
   ```bash
   ng generate service services/my-service
   ```

3. **Add routes**: Update `app.routes.ts`

4. **Add HTTP calls**: Extend services with new API endpoints

## Troubleshooting

**Angular can't reach API during development**
- Ensure proxy.conf.json points to correct backend URL (localhost:7118)
- Check that backend is running and CORS is not an issue
- Backend must accept requests from http://localhost:4200

**Styles not loading**
- Clear browser cache (Ctrl+F5 or Cmd+Shift+R)
- Rebuild Angular app

**404 on refresh after ng build**
- Add fallback route in Program.cs (already done with `MapFallbackToFile`)
- This redirects unknown routes to index.html for Angular routing
