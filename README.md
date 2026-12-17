# Salary Calculator

Enter a **fixed annual CTC** and see the monthly salary split (Basic, HRA, Conveyance, Education, Other),
the provident fund (employer and employee), the new-regime income tax and the **monthly take-home**.

It is a React page that works out everything **in the browser**, so it runs as plain static files with no server.
The same rules also exist as small C# services, which the page can optionally use instead.

## Use it online

https://vasanthakumarkannathasan.github.io/SalaryCalculator/

The page is published by GitHub Actions on every push to `main` that changes `web/`
(see `.github/workflows/pages.yml`). One-time setup: in the repository, open **Settings, Pages** and set
**Source** to **GitHub Actions**.

Nothing you type leaves your browser.

## Run the static page yourself

```powershell
cd web
npm install
npm test            # the calculation tests (Node's built-in test runner)
npm run build       # writes the static page to web/dist
```

Open `web/dist` with any static file server, for example `python -m http.server --directory web/dist`.
Needs Node.js 22.18 or newer.

## Run it with the C# services (optional)

```powershell
.\run-all.ps1
```

Builds everything, starts the three services (one window each) and opens http://localhost:5000.
In this mode the page sends the CTC to the gateway instead of calculating in the browser.
Needs the .NET 9 SDK and Node.js. Close the service windows to stop it.

| Part | Port | What it does |
|---|---|---|
| `src/Gateway.Api` | 5000 | The only API the page calls (`POST /api/calculate`). Calls the two services below, works out the take-home, and serves the page. |
| `src/Salary.Api` | 5001 | Fixed CTC to Basic, HRA, Conveyance, Education, Other and PF (`POST /api/structure`). |
| `src/Tax.Api` | 5002 | New-regime income tax with the slab-by-slab working (`POST /api/tax`). |
| `src/Contracts` | | Request and response records, and the rounding rule, shared by the services. |

Each API has a `.http` file with ready-made requests and serves its OpenAPI document at `/openapi/v1.json` in Development.

## One calculation, two implementations

| | Where | Used by |
|---|---|---|
| TypeScript | `web/src/calculation` | the static page |
| C# | `src/Salary.Api`, `src/Tax.Api` | the services (API mode) |

Both follow the same rules and use whole-number arithmetic, so they give identical results.
They are tested against the same expected values. The rules are:

- Salary: Basic is 4/9 of the monthly total, HRA 60% and Conveyance 10% of Basic, Education 6,000, PF 12%.
  In `src/Salary.Api/appsettings.json` and `web/src/calculation/rules.ts`.
- Tax: new-regime slabs, standard deduction, rebate, surcharge and cess for FY 2026-27.
  In `src/Tax.Api/appsettings.json` and `web/src/calculation/rules.ts`.

Change a rule in both places. `web/src/components/HowItWorks.tsx` describes the rules in words.

## Tests

```powershell
dotnet test              # the C# services
cd web; npm test         # the TypeScript calculation
```

## Move the C# services to a newer .NET

Change one number in `Directory.Build.props`:

```xml
<DotNetVersion>9</DotNetVersion>   <!-- 10 for .NET 10 -->
```

Install the matching SDK first. The target framework and the OpenAPI package version both follow this number.

## Working on the page

- `npm run build` makes the static page in `web/dist`.
- `npm run build:api` makes the version that calls the gateway, and writes it into `src/Gateway.Api/wwwroot`.

If the project folder's path contains `#` (for example `C# Practices`), Vite prints a warning about it, and two things follow:

- `npm run dev` (the Vite dev server) does not work in such a path. Rebuild with `npm run build` instead, or use a path without `#` (the dev server is already set up to proxy `/api` to the gateway).
- The build works as long as the page does not import asset files (images, SVG files) from `src`. Use inline SVG or put files in `web/public`.
