# TaskFlow – Task Management System

## Project Overview

TaskFlow is an ASP.NET Core Web API project designed to help users organize and manage their tasks and projects.

The application follows Onion Architecture to ensure separation of concerns, maintainability, and scalability.

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- LINQ
- JWT Authentication
- Swagger / OpenAPI
- Onion Architecture

## Architecture

The solution consists of four main projects:

- **TaskFlow\.Domain:** Contains entities and core business models.
- **TaskFlow\.Application:** Contains DTOs, interfaces, and business logic.
- **TaskFlow\.Infrastructure:** Contains database context, repositories, and data access implementations.
- **TaskFlow\.Api:** Contains controllers, middleware, filters, and API configuration.

## Database Design

The database contains the following main entities:

- **Users**
- **Projects**
- **Tasks**
- **Categories**

### Relationships

-

* One User can have many Projects.
* One Project can have many Tasks.
* One Category can have many Tasks.
* A Task may optionally belong to a Category.

### Entity Relationship Diagram (ERD)

*To be added.*

## Main Features

- User registration and login.
- Password hashing.
- JWT authentication and authorization.
- Create and manage projects.
- Create, retrieve, and update tasks.
- Task ownership validation.
- Task status and priority management.
- Entity Framework Core migrations.
- Asynchronous database operations.
- Swagger API documentation.

## User Stories

| #  | User Story                                                      | Status      |
| -- | --------------------------------------------------------------- | ----------- |
| 1  | As a user, I want to register an account.                       | Completed   |
| 2  | As a user, I want to log in securely.                           | Completed   |
| 3  | As a user, I want to create projects.                           | Completed   |
| 4  | As a user, I want to view my projects.                          | Completed   |
| 5  | As a user, I want to create tasks.                              | Completed   |
| 6  | As a user, I want to view my tasks.                             | Completed   |
| 7  | As a user, I want to update my tasks.                           | In Progress |
| 8  | As an administrator, I want to access protected admin features. | In Progress |
| 9  | As a user, I want to filter and paginate tasks.                 | In Progress |
| 10 | As a user, I want to view task statistics and reports.          | In Progress |

## Getting Started

1. Clone the repository.
2. Open `TaskFlow.Api.sln` using Visual Studio.
3. Configure the SQL Server connection string using User Secrets or environment variables.
4. Configure the JWT settings securely.
5. Apply Entity Framework Core migrations.
6. Run the `TaskFlow.Api` project.

## Security

Sensitive information such as database passwords and JWT secrets must not be committed to source control.

## Project Status

This project is being developed as part of an individual diploma project.
