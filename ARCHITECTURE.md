# EventSphere – System Architecture

## 1. Project Overview
EventSphere is an Event Management System developed using Angular, ASP.NET Core Web API, and SQL Server. It supports Super Admin, Event Organiser, and Participant roles.

## 2. Technology Stack
- **Frontend:** Angular
- **Backend:** ASP.NET Core Web API (.NET 10)
- **Database:** SQL Server / Azure SQL Database
- **ORM:** Entity Framework Core
- **Authentication:** JWT
- **Password Security:** BCrypt
- **CI/CD:** GitHub Actions
- **Cloud Hosting:** Azure App Service and Azure Static Web Apps

## 3. System Architecture
The application follows a three-layer architecture:

1. **Presentation Layer:** Angular provides the user interface and communicates with backend APIs using HTTP requests.
2. **Business Logic Layer:** ASP.NET Core Web API handles authentication, authorization, event management, bookings, and application logic.
3. **Data Access Layer:** Entity Framework Core communicates with SQL Server to store and retrieve application data.

## 4. Authentication Flow
1. The user submits login credentials through Angular.
2. The backend validates the credentials.
3. The backend generates a JWT token.
4. Angular uses the token when making protected API requests.
5. The backend validates the token and checks the user's role before allowing access.

## 5. Database Communication
The backend uses Entity Framework Core to communicate with SQL Server. The database stores user, event, booking, and related application information.

## 6. Deployment Architecture
- Angular frontend is hosted on Azure Static Web Apps.
- ASP.NET Core Web API is hosted on Azure App Service.
- SQL Server database is hosted on Azure SQL Database.
- GitHub Actions automates build, validation, and deployment workflows.

## 7. Source Code
The complete project source code and CI/CD workflows are maintained in the GitHub repository.