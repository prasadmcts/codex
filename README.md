# School Management System (Grades 1-10)

This repository contains a full-stack school management starter project:

- **Frontend**: React + Vite (`frontend/`)
- **Backend API**: ASP.NET Core Web API with Entity Framework Core (`backend/SchoolManagement.Api/`)
- **Database**: SQL Server Express via EF Core SQL Server provider

## Features

- Manage students from **grade 1 to grade 10**
- Manage teachers and classrooms
- Enroll students into grade-matching classrooms
- Record grade entries per enrollment
- Dashboard UI with grade filter and enrollment register

## Backend setup (.NET + SQL Express)

1. Ensure SQL Server Express is running.
2. Update connection string in `backend/SchoolManagement.Api/appsettings.json` if needed.
3. Run backend:

```bash
cd backend/SchoolManagement.Api
dotnet restore
dotnet ef database update
dotnet run
```

API base URL defaults to `https://localhost:5001`.

## Frontend setup (React)

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at `http://localhost:5173` and calls backend API at `https://localhost:5001/api` by default.

To override API URL:

```bash
VITE_API_BASE_URL=https://localhost:5001/api npm run dev
```
