USE APBD;

-- Movies
INSERT INTO Movies (Title, Director, DurationMinutes, Genre) VALUES
('The Grand Illusion', 'Jean Renoir', 114, 'Drama'),
('Metropolis', 'Fritz Lang', 153, 'Sci-Fi'),
('Solaris', 'Andrei Tarkovsky', 167, 'Sci-Fi'),
('Amarcord', 'Federico Fellini', 123, 'Comedy');

-- Halls
INSERT INTO Halls (Name, Capacity, Type) VALUES
('Hall A', 200, 'IMAX'),
('Hall B', 150, 'Standard'),
('Hall C', 80, 'VIP'),
('Hall D', 120, 'Standard');

-- Customers
INSERT INTO Customers (FirstName, LastName, Email, Phone) VALUES
('Anna', 'Kowalska', 'anna@email.com', '123456789'),
('Jan', 'Nowak', 'jan@email.com', '234567891'),
('Maria', 'Wisniewska', 'maria@email.com', '345678912'),
('Piotr', 'Zielinski', 'piotr@email.com', '456789123'),
('Katarzyna', 'Lewandowska', 'kasia@email.com', '567891234');

-- Screenings
INSERT INTO Screenings (MovieId, HallId, ScreeningDate, TicketPrice, AvailableSeats) VALUES
(1, 1, '2026-06-15 18:00:00', 35.00, 195),
(2, 2, '2026-06-16 20:00:00', 28.00, 148),
(3, 3, '2026-06-15 20:30:00', 55.00, NULL),
(4, 4, '2026-06-17 17:00:00', 25.00, 118),
(1, 2, '2026-06-18 19:00:00', 30.00, 150);

-- Tickets
INSERT INTO Tickets (ScreeningId, CustomerId, SeatNumber, PurchasedAt) VALUES
(1, 1, 'A12', '2026-06-10 14:30:00'),
(1, 2, 'A13', '2026-06-11 09:00:00'),
(2, 3, 'B5', '2026-06-12 11:15:00'),
(3, 3, 'V3', '2026-06-12 16:45:00'),
(4, 4, 'D1', '2026-06-13 10:00:00'),
(4, 5, 'D2', '2026-06-13 10:05:00');