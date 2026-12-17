# AERION – Drone Analytics System

A Windows desktop application combining a C# Windows Forms interface with Python-based data processing and experimental analytics.

## Included components

- C# Windows Forms desktop application (`AERION.WinForms`).
- Python analytics and prediction scripts (`AERION_Python`).
- Project dataset, model artifacts, generated summaries, and reports.

## Requirements

- Windows.
- .NET 10 SDK (Windows desktop workload).
- Python with the packages listed in `AERION_Python/requirements.txt`.

## Local login configuration

The repository contains no default login credentials. After extracting the project, double-click `Setup-Local-Login.bat` and enter a local demo username and password when prompted. Restart Visual Studio before running the app. The helper stores credentials as Windows user environment variables and does not write them into project files. This client-side login is for demonstration only, not production-grade authentication.

## Initial setup

1. Install the required .NET SDK and Python packages.
2. Open `AERION.sln` in Visual Studio.
3. Run the Python initialization script in `AERION_Python` to prepare the analytics outputs and models.
4. Configure the two local login environment variables.
5. Build and run the Windows Forms project.

The Python executable can be selected with the optional `AERION_PYTHON_EXE` environment variable.

## Important limitations

This is an academic/portfolio project. The included dataset's provenance was not documented in the supplied files; verify its source and usage rights before relying on or redistributing it. Predictive outputs are experimental and should not be used for real-world flight-safety, maintenance, financial, or operational decisions without independent validation.
