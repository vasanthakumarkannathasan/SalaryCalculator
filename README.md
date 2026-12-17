# Salary Calculator

Enter a **fixed annual CTC** and see the monthly salary split (Basic, HRA, Conveyance, Education, Other),
the provident fund (employer and employee), the new-regime income tax and the **monthly take-home**.
Small C# services, a React page, no database.

## Run it

```powershell
.\run-all.ps1
```

Builds everything, starts the three services (one window each) and opens http://localhost:5000.
Needs the .NET 9 SDK and Node.js. Close the service windows to stop the app.

## How it fits together

| Part | Port | What it does |
|---|---|---|
| `src/Gateway.Api` | 5000 | The only API the page calls (`POST /api/calculate`). Calls the two services below, works out the take-home, and serves the built page. |
| `src/Salary.Api` | 5001 | Fixed CTC to Basic, HRA, Conveyance, Education, Other and PF (`POST /api/structure`). |
| `src/Tax.Api` | 5002 | New-regime income tax with the slab-by-slab working (`POST /api/tax`). |
| `src/Contracts` | | Request/response records and the rounding rule shared by the services. |
| `web` | | React + TypeScript page (plain CSS, no UI library). |
| `tests` | | xUnit tests that run against the real rule files. |

Each API has a `.http` file with ready-made requests and serves its OpenAPI document at `/openapi/v1.json` in Development.

## Rules live in settings, not code

- `src/Salary.Api/appsettings.json`, section `SalaryRules`: Basic = monthly total / 2.25 (4/9), HRA 60% and Conveyance 10% of Basic, Education 6,000, PF 12%, and the minimum and maximum CTC.
- `src/Tax.Api/appsettings.json`, section `TaxRules`: new-regime slabs, standard deduction, rebate, surcharge and cess for FY 2026-27.

`web/src/components/HowItWorks.tsx` describes these rules in words. Update it when you change them.

## Tests

```powershell
dotnet test
```

## Move to a newer .NET

Change one number in `Directory.Build.props`:

```xml
<DotNetVersion>9</DotNetVersion>   <!-- 10 for .NET 10 -->
```

Install the matching SDK first. The target framework and the OpenAPI package version both follow this number.

## Working on the page

`npm run build` in `web/` writes the page into `src/Gateway.Api/wwwroot`, which the gateway serves.

This folder's path contains `#` (`C# Practices`). Vite prints a warning about it, and two things follow:

- `npm run dev` (the Vite dev server) does not work in a path containing `#`. Rebuild with `npm run build` instead, or move the project to a path without `#` (the dev server is already set up to proxy `/api` to the gateway).
- The build works as long as the page does not import asset files (images, SVG files) from `src`. Use inline SVG or put files in `web/public`.
