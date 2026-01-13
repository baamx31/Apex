Apex Event Management System


Project Overview
This project is a distributed event management system built as part of the CIS2058-N coursework. The system lets users create events, choose suitable venues, reserve/cancel venue bookings, manage guests, make guest bookings, and assign staff to events. I built it using a service-based architecture so different responsibilities are separated into different services.
The solution contains three projects (services/apps):
•	Apex.Events – the main web app (Razor Pages) used to manage Events, Guests, Bookings, and Staff
•	Apex.Venues – a separate API service that stores venues, availability, and reservations
•	Apex.Catering – an additional API service that manages catering menus, food items, and catering bookings
The services communicate using HTTP APIs (REST), and each service manages its own data.


System Architecture
The application follows a microservice-style architecture:
•	Apex.Events is the “front end” service where the user interacts with the system
•	Apex.Venues is responsible for venue data, suitability, availability, and reservations
•	Apex.Catering is a separate catering service for menus and food bookings (extra service)
•	Communication between services is done using HttpClient + REST APIs
•	Each service has its own database strategy:
    1.	Apex.Events uses SQLite (events.db) and EF Core migrations
    2.	Apex.Venues uses SQLite stored in the user’s Documents folder (Apex.Venues.db) and seeds data in Development
    3.	Apex.Catering uses an in-memory EF Core database (resets when the service restarts)
This separation keeps each service focused and makes the system easier to maintain and extend.


Core Features in Apex.Events (Web App)
Events
•	Create and edit events (Title, Date, Location, Event Type)
•	View event details including event type and venue reservation info
•	Reserve a venue for an event (pulls available venues from Apex.Venues)
•	Cancel a venue reservation if needed
•	Cancel an event (soft-cancel). When an event is cancelled:
    1.	The venue reservation is released (best-effort call to Venues API)
    2.	Assigned staff records for that event are removed
    3.	The event is marked as cancelled in the database
Staff + Event Staffing
•	Managers can create and edit staff records
•	Staff records include:
    1.	Name, Email
    2.	Role (Manager or Team Leader)
    3.	First Aider flag (used for staffing checks)
•	Events have a Staffing page where staff can be assigned/removed
•	Staffing changes are restricted to Team Leaders or Managers
•	The staffing page also checks if the event has at least one First Aider assigned (so it’s easy to spot if an event is missing a first aider)
Guests
•	Add, edit, and view guest details
•	Deleting guests is restricted to Team Leaders or Managers (per access control requirements)
Bookings
•	Create a booking by selecting a guest and an event
•	“Mark attended” feature is available for bookings
•	Cancel booking (delete) is restricted to Team Leaders or Managers
•	Booking cancellation rules are enforced:
    1.	You can only cancel bookings for upcoming events
    2.	You cannot cancel bookings for past events or events that are already cancelled


User Access Control (Role-Based Restrictions)
To meet the coursework requirement for user access control, I added role-based permissions.
Restricted operations:
•	Create and edit staff details
Permitted Users: Managers only
(Staff/Create and Staff/Edit are locked to Manager role)
•	Adjust the staffing of an event
Permitted Users: Team Leaders or Managers
(Events/Staffing add/remove handlers are locked)
•	Permanently delete
Permitted Users: Team Leaders or Managers
(This applies to deletion pages such as Guests/Delete and Bookings/Delete)


APIs and Integration
Apex.Events → Apex.Venues Integration
Apex.Events consumes these endpoints from Apex.Venues:
•	GET /api/EventTypes
Used to retrieve available event types (Venue service event types)
•	GET /api/Availability
Used to fetch suitable reminders/venues for a selected event type and date (supports single date or date range)
•	POST /api/Reservations
Used to reserve a venue for an event (creates a reservation reference)
•	DELETE /api/Reservations/{reference}
Used to cancel a reservation and free up the venue availability again
DTOs are used to keep the data format consistent between services and avoid tight coupling.
•	Apex.Catering API (extra service)
Apex.Catering exposes endpoints for catering management
•	GET /api/FoodItems
List all food items
•	POST /api/FoodItems
Create food items (name/price etc.)
•	POST /api/Menus
Create a menu
•	POST /api/Menus/{menuId}/items/{foodItemId}
Attach food items to a menu
•	POST /api/Bookings
    1.	Create a catering booking linked to a client reference
    2.	This service is mainly tested through Swagger.


Technologies Used
•	ASP.NET Core (.NET 8)
•	Razor Pages (Apex.Events UI)
•	Entity Framework Core
•	SQLite (Events + Venues)
•	In-memory EF database (Catering)
•	RESTful APIs + HttpClient integration
•	Swagger (enabled in Apex.Catering)


Problems Faced and Solutions
A few main challenges I faced:
•	DTO and JSON alignment between services
The Venues API returns a specific JSON shape, so I had to make sure my DTOs in Apex.Events matched correctly. Small naming/type mismatches caused deserialization issues at first.
•	Venue availability and preventing double booking
In Apex.Venues I made availability records link to a reservation (1-to-1). A venue/date is considered unavailable if it already has a reservation, which prevents double booking.
•	Safe cancellation logic
Cancelling an event needed to clear the venue reservation and staff assignments without breaking if the Venues API is down. I handled it as a best-effort call and still cancel the event locally even if the external service fails.
•	File extension issues on Windows (README.md.txt)
I ran into the common Windows issue where extensions get hidden, so I enabled file name extensions to avoid accidentally creating README.md.txt.


How to Run the Project
a)	Open the solution in Visual Studio (Apex.sln)
b)	Set startup projects:
    1.	Apex.Events
    2.	Apex.Venues
(Optional: also run Apex.Catering if you want to test catering endpoints)
c)	Run the solution
d)	Apex.Events will open in the browser (main UI)
e)	Make sure Apex.Venues is running because:
    1.	Venue availability and reservations won’t work without it
    2.	The Venues base URL is set in Apex.Events/appsettings.json as: "VenuesApiBaseUrl": "https://localhost:7088/"
f)	If you run Apex.Catering, open Swagger at:
    1.	/swagger and test FoodItems, Menus, and Bookings endpoints


Typical workflow
1)	Create an Event
2)	Reserve a Venue for the event (from Availability list)
3)	Create Guests
4)	Create Guest Bookings for that event
5)	Assign Staff to the event and make sure there is a First Aider
6)	Mark bookings as attended / cancel bookings if needed


Microsoft (2025) ‘Razor Pages architecture and concepts in ASP.NET Core’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-10.0 (Accessed: 12 January 2026).

Microsoft (2025) ‘Model validation in ASP.NET Core MVC and Razor Pages’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0 (Accessed: 12 January 2026).

Microsoft (2024) ‘Model Binding in ASP.NET Core’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0 (Accessed: 12 January 2026).

Microsoft (2025) ‘Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks in ASP.NET Core’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0 (Accessed: 12 January 2026).

Microsoft (2025) ‘Role-based authorization in ASP.NET Core’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0 (Accessed: 12 January 2026).

Microsoft (2025) ‘Guidelines for using HttpClient’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines (Accessed: 12 January 2026).

Microsoft (2025) ‘Use the IHttpClientFactory’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory (Accessed: 12 January 2026).

Microsoft (2023) ‘Use IHttpClientFactory to implement resilient HTTP requests’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests (Accessed: 12 January 2026).

Polly Project (n.d.) ‘Meet Polly: The .NET resilience library’. Polly Docs. Available at: https://www.pollydocs.org/ (Accessed: 12 January 2026).

Microsoft (2025) ‘Serialization extension methods on HttpClient’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/httpclient-extensions (Accessed: 12 January 2026).

Microsoft (2025) ‘SQLite EF Core Database Provider’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/ef/core/providers/sqlite/ (Accessed: 12 January 2026).

OWASP Foundation (2025) ‘OWASP Top Ten Web Application Security Risks’. OWASP. Available at: https://owasp.org/www-project-top-ten/ (Accessed: 12 January 2026).

Microsoft (2025) ‘Get started with Swashbuckle and ASP.NET Core’. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-8.0 (Accessed: 12 January 2026).

Swagger (OpenAPI) (n.d.) ‘OpenAPI Specification’. Swagger.io. Available at: https://swagger.io/specification/ (Accessed: 12 January 2026).



Author: Shaban
Student ID: S3228381
Module: CIS2058-N
