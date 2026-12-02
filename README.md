
# Favorite Games 🎮

Favorite Games is an ASP.NET Core MVC web application for managing and exploring a personal collection of video games. Built as a student project for .NET Web Development at Waukesha County Technical College (WCTC).

**Live Website:** https://favorite-games-ah6153.azurewebsites.net

## Features

- Browse a collection of video games.
- View game details, including genre, developer, release year, and rating.
- Add, edit, and delete games with administrator permissions.
- Write and view game reviews.
- Explore a featured game on the homepage.
- Register, sign in, and sign out of user accounts.
- Display personalized usernames in the navigation bar.
- Protect administrative actions using role-based authorization.
- Navigate with helpful empty-state messages and custom error pages.
- Retrieve and manage game data through a REST API.

## Technologies Used

- C# and ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- REST API and JSON
- Data Transfer Objects (DTOs)
- Razor Views
- HTML, CSS, and Bootstrap 5
- Bootswatch Darkly theme
- Microsoft Azure App Service

## Midterm Improvements

1. **Site-wide dark gaming theme:** Replaced the original light theme with Darkly and updated the navigation to create a consistent gaming-inspired appearance.
2. **Redesigned game cards:** Added rating badges, genre, release year, developer information, and clearer navigation buttons.
3. **Improved game details and reviews:** Organized game information into columns, added prominent ratings, improved review cards, and added navigation back to the collection.

## Authentication and Authorization

Favorite Games uses ASP.NET Core Identity to manage user accounts and role-based permissions.

- Anonymous visitors can browse games and read reviews.
- Registered users can sign in and submit reviews.
- Users with the `GameAdmin` role can create, edit, and delete games.
- Unauthorized users are prevented from accessing protected actions.

## REST API

The Favorite Games REST API provides access to game data in JSON format.

**Base URL:** https://favorite-games-ah6153.azurewebsites.net

| Method | Endpoint | Description | Access |
|---|---|---|---|
| GET | `/api/Games` | Retrieve all games | Public |
| GET | `/api/Games/{id}` | Retrieve a game and its reviews | Public |
| GET | `/api/Games/count` | Retrieve the total number of games | Public |
| POST | `/api/Games` | Create a new game | GameAdmin |
| DELETE | `/api/Games/{id}` | Delete a game | GameAdmin |

The API uses DTOs to control returned data and validate incoming requests. The game count endpoint is implemented using a minimal API.

### Example POST Request

```json
{
  "name": "Example Game",
  "genre": "RPG",
  "developer": "Example Developer",
  "yearReleased": 2026,
  "rating": 8
}
```

### HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | A new game was created |
| 204 No Content | A game was successfully deleted |
| 400 Bad Request | Invalid request data |
| 401 Unauthorized | User is not signed in |
| 403 Forbidden | User does not have the required role |
| 404 Not Found | Requested game does not exist |

### API Tester

The application includes a browser-based API tester for sending HTTP requests and viewing responses.

https://favorite-games-ah6153.azurewebsites.net/api-tester.html

## Interactive Game Collection

The game collection page uses JavaScript and the REST API to perform actions without reloading the page.

- **Show Reviews:** Displays a game's reviews directly on its card.
- **Add it:** Allows GameAdmin users to create games using the quick-add form.
- **Remove:** Allows GameAdmin users to delete games directly from the collection page.

These features use the Fetch API to send GET, POST, and DELETE requests.

## Running Locally

1. Clone the GitHub repository.
2. Open the project folder in VS Code or Visual Studio.
3. Install the appropriate .NET SDK and configure a SQL Server connection.
4. Set the `DefaultConnection` connection string using .NET user secrets or local configuration.
5. Apply database migrations:

   ```bash
   dotnet ef database update
   ```

6. Start the application:

   ```bash
   dotnet watch
   ```

7. Open the localhost URL displayed in the terminal.

## Author

Alik Hansen  
Waukesha County Technical College  
IT Web/Software Development
