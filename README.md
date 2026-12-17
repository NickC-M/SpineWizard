# SpineWizard 🧙‍♂️

A magic-themed bookstore management system built with ASP.NET Core, Entity Framework Core, SQL Server, and React.

SpineWizard is a personal full-stack development project focused on refreshing my REST API skills, learning React, and gaining practical experience with modern application architecture.

Tech Stack

Backend

C#
ASP.NET Core 10 Web API
Entity Framework Core
SQL Server

Frontend

React
Vite
JavaScript
CSS

Testing

xUnit
Moq
Architecture


The backend follows a layered architecture:

API: Handles HTTP requests and responses.

Application: Contains business logic, services, and DTOs.

Core: Contains domain entities and interfaces.

Infrastructure: Handles database access and repository implementations.


Current Features

Book management CRUD endpoints.

SQL Server integration using EF Core.

Repository and service patterns.

DTOs and request validation.

Duplicate ISBN validation.

Swagger API documentation.


Getting Started

Prerequisites

.NET 10 SDK

SQL Server

Visual Studio or another compatible IDE


Setup

Clone the repository:

bash  
git clone <repository-url>


Configure your SQL Server connection string in appsettings.json.

Restore dependencies:

bash  
dotnet restore


Apply database migrations:

bash  
dotnet ef database update --project src/SpineWizard.Infrastructure --startup-project src/SpineWizard.API


Run the API:

bash  
dotnet run --project src/SpineWizard.API


Open Swagger at:


https://localhost:<port>/swagger


Roadmap

Project setup and architecture

Book management API

Unit testing with xUnit and Moq

React frontend

Inventory and supplier management

Shopping cart and sales

Authentication and authorization

Integration testing

Deployment

Project Status



Currently in development. The initial Book Management API is implemented, with automated testing and frontend development planned next.
