USE TicketDB;

IF NOT EXISTS (SELECT name FROM sys.tables WHERE name = 'Tickets')
BEGIN
    CREATE TABLE Tickets (ID INT PRIMARY KEY IDENTITY(1, 1), PassengerName NVARCHAR(255), FlightNumber NVARCHAR(255), DepartureTime NVARCHAR(255), TicketClass NVARCHAR(255));
END

DELETE FROM Tickets;

DECLARE @JsonData NVARCHAR(MAX);
SELECT @JsonData = BulkColumn FROM OPENROWSET(BULK '<Path to project>\tickets.json', SINGLE_NCLOB) as JsonData;
INSERT INTO Tickets (PassengerName, FlightNumber, DepartureTime, TicketClass) SELECT PassengerName, FlightNumber, DepartureTime, TicketClass FROM OPENJSON(@JsonData) WITH (PassengerName NVARCHAR(255), FlightNumber NVARCHAR(255), DepartureTime NVARCHAR(255), TicketClass NVARCHAR(255));