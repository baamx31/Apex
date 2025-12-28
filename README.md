Apex Event Management System

Project Overview

This project is a distributed event management system built as part of the CIS2058-N coursework. The system allows users to create events, select suitable venues, make reservations, and manage bookings using a service-based architecture.
The solution is split into two main services:

•	Apex.Events – manages events, staff, guests, and venue selection

•	Apex.Venues – manages venues, availability, and reservations

The services communicate using HTTP APIs.

1)	System Architecture

The application follows a microservice-style architecture:

•	Apex.Events acts as the main service where events are created and managed

•	Apex.Venues is a separate service responsible for venue data and availability

•	Communication between services is handled using HttpClient and REST APIs

•	Each service uses its own SQLite database

This separation improves scalability and keeps responsibilities clear.

2)	APIs and Integration
The Apex.Events service consumes the following endpoints from Apex.Venues:

•	GET /api/EventTypes  
Used to retrieve available event types

•	GET /api/Availability  
Used to fetch suitable venues for a selected event type and date range

•	POST /api/Reservations  
Used to reserve a venue for an event

•	DELETE /api/Reservations/{reference}  
Used to cancel a venue reservation

DTOs are used to ensure correct data transfer between services.

3)	Technologies Used

•	ASP.NET Core (.NET 8)

•	Entity Framework Core

•	SQLite

•	RESTful APIs

•	Swagger for API testing


4)	Problems Faced and Solutions

One of the main challenges was ensuring that the Apex.Events service correctly matched the data format returned by Apex.Venues.  

•	This required careful alignment of DTOs and JSON properties.

•	Another challenge was handling venue availability and preventing double bookings.  

•	This was solved by linking reservations directly to availability records in the database.

•	File extension issues on Windows (e.g. README.md.txt) were also encountered and resolved by enabling file name extensions.

5)	How to Run the Project


i.	Open the solution in Visual Studio

ii.	Set both Apex.Events and Apex.Venues as startup projects

iii.	Run the application

iv.	Use Swagger UI to test API endpoints

v.	Create an event and select a venue based on availability

Author: Shaban
Student ID: S3228381
Module: CIS2058-N  



