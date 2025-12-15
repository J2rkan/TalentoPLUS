# TalentoPLUS

TalentoPLUS is a comprehensive employee management system built with Clean Architecture principles. It features a Web Application for administration and a RESTful API for external integrations.

## Features

- **Employee Management**: Create, Read, Update, and Delete employees.
- **Bulk Import**: Import employees from Excel files.
- **PDF Generation**: Download employee resumes as PDFs.
- **AI Integration**: Use Gemini AI to query employee data using natural language (API).
- **Authentication**: Secure login for administrators.

## Architecture

The solution follows Clean Architecture:
- **TalentoPlus.Domain**: Core entities and interfaces.
- **TalentoPlus.Application**: Business logic, handlers, and DTOs.
- **TalentoPlus.Infrastructure**: Data access, external services (Email, PDF, Excel, AI).
- **TalentoPlus.Web**: MVC Web Application (Frontend).
- **TalentoPlus.API**: REST API.

## Prerequisites

- Docker & Docker Compose

## Getting Started

1. **Clone the repository**
2. **Run with Docker Compose**:
   ```bash
   docker-compose up -d --build
   ```
3. **Access the Application**:
   - **Web App**: http://localhost:5000
   - **API Swagger**: http://localhost:5001/index.html

## Default Credentials

- **Email**: `admin@talentoplus.com`
- **Password**: `Admin123!`

## API Endpoints

- `GET /api/employees`: List all employees.
- `POST /api/employees/register`: Register a new employee.
- `POST /api/auth/login`: Login for employees (simulated).
- `POST /api/ai/query`: Query data using natural language.

## Troubleshooting

- If you encounter "Empty reply from server" with `curl`, use the `--http1.1` flag.
- Check logs with `docker logs talentoplus-web-1` or `docker logs talentoplus-api-1`.
