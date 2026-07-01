CREATE DATABASE PROJECT;
USE PROJECT;
CREATE TABLE streaming_catalog (
    movie_id INT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    platform VARCHAR(50) NOT NULL,
    genre VARCHAR(100),
    release_year INT,
    director VARCHAR(255),
    imdb_rating DECIMAL(3, 1),
    duration_mins INT
);
INSERT INTO streaming_catalog (movie_id, title, platform, genre, release_year, director, imdb_rating, duration_mins) 
VALUES 
-- ------------------------------------------------------------------------------
-- NETFLIX MOVIES (IDs 1 - 100)
-- ------------------------------------------------------------------------------
(1, 'Red Notice', 'Netflix', 'Action/Comedy', 2021, 'Rawson Marshall Thurber', 6.3, 118),
(2, 'Don''t Look Up', 'Netflix', 'Comedy/Sci-Fi', 2021, 'Adam McKay', 7.2, 138),
(3, 'The Adam Project', 'Netflix', 'Action/Sci-Fi', 2022, 'Shawn Levy', 6.7, 106),
(4, 'Bird Box', 'Netflix', 'Horror/Sci-Fi', 2018, 'Susanne Bier', 6.6, 124),
(5, 'The Gray Man', 'Netflix', 'Action/Thriller', 2022, 'Anthony & Joe Russo', 6.5, 122),
(6, 'Extraction', 'Netflix', 'Action/Thriller', 2020, 'Sam Hargrave', 6.7, 116),
(7, 'Glass Onion', 'Netflix', 'Crime/Comedy', 2022, 'Rian Johnson', 7.1, 139),
(8, 'Spenser Confidential', 'Netflix', 'Action/Comedy', 2020, 'Peter Berg', 6.2, 111),
(9, '6 Underground', 'Netflix', 'Action/Thriller', 2019, 'Michael Bay', 6.1, 128),
(10, 'Enola Holmes', 'Netflix', 'Adventure/Mystery', 2020, 'Harry Bradbeer', 6.6, 123),
(11, 'The Irishman', 'Netflix', 'Crime/Drama', 2019, 'Martin Scorsese', 7.8, 209),
(12, 'The Kissing Booth', 'Netflix', 'Romance/Comedy', 2018, 'Vince Marcello', 5.9, 105),
(13, 'Roma', 'Netflix', 'Drama', 2018, 'Alfonso Cuarón', 7.7, 135),
(14, 'Marriage Story', 'Netflix', 'Drama', 2019, 'Noah Baumbach', 7.9, 137),
(15, 'Extraction 2', 'Netflix', 'Action/Thriller', 2023, 'Sam Hargrave', 7.0, 122),
(16, 'Murder Mystery', 'Netflix', 'Comedy/Mystery', 2019, 'Kyle Newacheck', 6.0, 97),
(17, 'The Old Guard', 'Netflix', 'Action/Fantasy', 2020, 'Gina Prince-Bythewood', 6.6, 125),
(18, 'Army of the Dead', 'Netflix', 'Action/Horror', 2021, 'Zack Snyder', 5.7, 148),
(19, 'Hustle', 'Netflix', 'Drama/Sports', 2022, 'Jeremiah Zagar', 7.3, 117),
(20, 'The Tinder Swindler', 'Netflix', 'Documentary', 2022, 'Felicity Morris', 7.1, 114),
(21, 'Purple Hearts', 'Netflix', 'Romance/Drama', 2022, 'Elizabeth Allen Rosenbaum', 6.7, 122),
(22, 'The Sea Beast', 'Netflix', 'Animation/Adventure', 2022, 'Chris Williams', 7.0, 115),
(23, 'Enola Holmes 2', 'Netflix', 'Adventure/Mystery', 2022, 'Harry Bradbeer', 6.7, 129),
(24, 'The Good Nurse', 'Netflix', 'Crime/Drama', 2022, 'Tobias Lindholm', 6.8, 121),
(25, 'Tick, Tick... Boom!', 'Netflix', 'Musical/Drama', 2021, 'Lin-Manuel Miranda', 7.5, 115),
(26, 'Pinocchio', 'Netflix', 'Animation/Fantasy', 2022, 'Guillermo del Toro', 7.6, 117),
(27, 'Luther: The Fallen Sun', 'Netflix', 'Crime/Thriller', 2023, 'Jamie Payne', 6.4, 129),
(28, 'They Cloned Tyrone', 'Netflix', 'Comedy/Sci-Fi', 2023, 'Juel Taylor', 6.6, 119),
(29, 'Heart of Stone', 'Netflix', 'Action/Thriller', 2023, 'Tom Harper', 5.7, 122),
(30, 'Leave the World Behind', 'Netflix', 'Thriller/Sci-Fi', 2023, 'Sam Esmail', 6.5, 141),
(31, 'Society of the Snow', 'Netflix', 'Drama/Thriller', 2023, 'J.A. Bayona', 7.8, 144),
(32, 'Maestro', 'Netflix', 'Biography/Drama', 2023, 'Bradley Cooper', 6.5, 129),
(33, 'Rebel Moon', 'Netflix', 'Sci-Fi/Action', 2023, 'Zack Snyder', 5.2, 134),
(34, 'The Killer', 'Netflix', 'Action/Thriller', 2023, 'David Fincher', 6.7, 118),
(35, 'Nyad', 'Netflix', 'Biography/Drama', 2023, 'Jimmy Chin', 7.1, 121),
(36, 'Rustin', 'Netflix', 'Biography/Drama', 2023, 'George C. Wolfe', 6.5, 106),
(37, 'Damsel', 'Netflix', 'Fantasy/Action', 2024, 'Juan Carlos Fresnadillo', 6.1, 110),
(38, 'Lift', 'Netflix', 'Action/Comedy', 2024, 'F. Gary Gray', 5.5, 104),
(39, 'Spaceman', 'Netflix', 'Sci-Fi/Drama', 2024, 'Johan Renck', 5.8, 107),
(40, 'Atlas', 'Netflix', 'Sci-Fi/Action', 2024, 'Brad Peyton', 5.6, 118),
(41, 'Hit Man', 'Netflix', 'Comedy/Crime', 2024, 'Richard Linklater', 6.9, 115),
(42, 'Okja', 'Netflix', 'Adventure/Drama', 2017, 'Bong Joon Ho', 7.3, 120),
(43, 'Mudbound', 'Netflix', 'Drama', 2017, 'Dee Rees', 7.4, 134),
(44, 'The Ballad of Buster Scruggs', 'Netflix', 'Comedy/Western', 2018, 'Joel & Ethan Coen', 7.3, 133),
(45, 'Outlaw King', 'Netflix', 'Action/History', 2018, 'David Mackenzie', 6.9, 121),
(46, 'Triple Frontier', 'Netflix', 'Action/Thriller', 2019, 'J.C. Chandor', 6.4, 125),
(47, 'Dolemite Is My Name', 'Netflix', 'Comedy/Biography', 2019, 'Craig Brewer', 7.2, 118),
(48, 'The King', 'Netflix', 'Biography/Drama', 2019, 'David Michôd', 7.3, 140),
(49, 'Klaus', 'Netflix', 'Animation/Adventure', 2019, 'Sergio Pablos', 8.2, 96),
(50, 'The Two Popes', 'Netflix', 'Biography/Comedy', 2019, 'Fernando Meirelles', 7.6, 125),
(51, 'Da 5 Bloods', 'Netflix', 'Drama/War', 2020, 'Spike Lee', 6.5, 154),
(52, 'Project Power', 'Netflix', 'Action/Sci-Fi', 2020, 'Henry Joost', 6.0, 113),
(53, 'The Trial of the Chicago 7', 'Netflix', 'Drama/History', 2020, 'Aaron Sorkin', 7.7, 129),
(54, 'Mank', 'Netflix', 'Biography/Comedy', 2020, 'David Fincher', 6.8, 131),
(55, 'Pieces of a Woman', 'Netflix', 'Drama', 2020, 'Kornél Mundruczó', 7.0, 126),
(56, 'Malcolm & Marie', 'Netflix', 'Drama/Romance', 2021, 'Sam Levinson', 6.6, 106),
(57, 'I Care a Lot', 'Netflix', 'Comedy/Crime', 2020, 'J Blakeson', 6.3, 118),
(58, 'The Dig', 'Netflix', 'Biography/Drama', 2021, 'Simon Stone', 7.1, 112),
(59, 'The Mitchells vs. the Machines', 'Netflix', 'Animation/Adventure', 2021, 'Michael Rianda', 7.6, 113),
(60, 'Fear Street Part 1: 1994', 'Netflix', 'Horror/Mystery', 2021, 'Leigh Janiak', 6.2, 107),
(61, 'Blood Red Sky', 'Netflix', 'Action/Horror', 2021, 'Peter Thorwarth', 6.1, 121),
(62, 'The Power of the Dog', 'Netflix', 'Drama/Western', 2021, 'Jane Campion', 6.8, 125),
(63, 'The Unforgivable', 'Netflix', 'Drama/Thriller', 2021, 'Nora Fingscheidt', 7.1, 112),
(64, 'The Matrix', 'Netflix', 'Action/Sci-Fi', 1999, 'Lana & Lilly Wachowski', 8.7, 136),
(65, 'Inception', 'Netflix', 'Action/Sci-Fi', 2010, 'Christopher Nolan', 8.8, 148),
(66, 'The Dark Knight', 'Netflix', 'Action/Crime', 2008, 'Christopher Nolan', 9.0, 152),
(67, 'Pulp Fiction', 'Netflix', 'Crime/Drama', 1994, 'Quentin Tarantino', 8.9, 154),
(68, 'Forrest Gump', 'Netflix', 'Drama/Romance', 1994, 'Robert Zemeckis', 8.8, 142),
(69, 'Fight Club', 'Netflix', 'Drama', 1999, 'David Fincher', 8.8, 139),
(70, 'The Shawshank Redemption', 'Netflix', 'Drama', 1994, 'Frank Darabont', 9.3, 142),
(71, 'Goodfellas', 'Netflix', 'Biography/Crime', 1990, 'Martin Scorsese', 8.7, 145),
(72, 'Gladiator', 'Netflix', 'Action/Adventure', 2000, 'Ridley Scott', 8.5, 155),
(73, 'Interstellar', 'Netflix', 'Adventure/Sci-Fi', 2014, 'Christopher Nolan', 8.7, 169),
(74, 'Parasite', 'Netflix', 'Drama/Thriller', 2019, 'Bong Joon Ho', 8.5, 132),
(75, 'Se7en', 'Netflix', 'Crime/Drama', 1995, 'David Fincher', 8.6, 127),
(76, 'Shrek', 'Netflix', 'Animation/Comedy', 2001, 'Andrew Adamson', 7.9, 90),
(77, 'Superbad', 'Netflix', 'Comedy', 2007, 'Greg Mottola', 7.6, 113),
(78, 'The Hangover', 'Netflix', 'Comedy', 2009, 'Todd Phillips', 7.7, 100),
(79, 'Step Brothers', 'Netflix', 'Comedy', 2008, 'Adam McKay', 6.9, 98),
(80, 'Crazy Rich Asians', 'Netflix', 'Comedy/Romance', 2018, 'Jon M. Chu', 6.9, 120),
(81, 'Notting Hill', 'Netflix', 'Comedy/Romance', 1999, 'Roger Michell', 7.2, 124),
(82, 'Love Actually', 'Netflix', 'Comedy/Drama', 2003, 'Richard Curtis', 7.6, 135),
(83, 'La La Land', 'Netflix', 'Comedy/Drama', 2016, 'Damien Chazelle', 8.0, 128),
(84, 'The Conjuring', 'Netflix', 'Horror/Mystery', 2013, 'James Wan', 7.5, 112),
(85, 'Get Out', 'Netflix', 'Horror/Mystery', 2017, 'Jordan Peele', 7.8, 104),
(86, 'Hereditary', 'Netflix', 'Horror/Mystery', 2018, 'Ari Aster', 7.3, 127),
(87, 'Mad Max: Fury Road', 'Netflix', 'Action/Adventure', 2015, 'George Miller', 8.1, 120),
(88, 'John Wick', 'Netflix', 'Action/Crime', 2014, 'Chad Stahelski', 7.4, 101),
(89, 'Jurassic Park', 'Netflix', 'Action/Adventure', 1993, 'Steven Spielberg', 8.2, 127),
(90, 'Avengers: Endgame', 'Netflix', 'Action/Adventure', 2019, 'Anthony & Joe Russo', 8.4, 181),
(91, 'Moonlight', 'Netflix', 'Drama', 2016, 'Barry Jenkins', 7.4, 111),
(92, 'Spotlight', 'Netflix', 'Biography/Crime', 2015, 'Tom McCarthy', 8.1, 129),
(93, '12 Years a Slave', 'Netflix', 'Biography/Drama', 2013, 'Steve McQueen', 8.1, 134),
(94, 'My Octopus Teacher', 'Netflix', 'Documentary', 2020, 'Pippa Ehrlich', 8.1, 85),
(95, '13th', 'Netflix', 'Documentary', 2016, 'Ava DuVernay', 8.2, 100),
(96, 'Train to Busan', 'Netflix', 'Action/Horror', 2016, 'Yeon Sang-ho', 7.6, 118),
(97, 'City of God', 'Netflix', 'Crime/Drama', 2002, 'Fernando Meirelles', 8.6, 130),
(98, 'Pan''s Labyrinth', 'Netflix', 'Drama/Fantasy', 2006, 'Guillermo del Toro', 8.2, 118),
(99, 'Amélie', 'Netflix', 'Comedy/Romance', 2001, 'Jean-Pierre Jeunet', 8.3, 122),
(100, 'Oldboy', 'Netflix', 'Action/Drama', 2003, 'Park Chan-wook', 8.4, 120),

-- ------------------------------------------------------------------------------
-- AMAZON PRIME MOVIES (IDs 101 - 200)
-- ------------------------------------------------------------------------------
(101, 'The Tomorrow War', 'Prime', 'Action/Sci-Fi', 2021, 'Chris McKay', 6.6, 138),
(102, 'Coming 2 America', 'Prime', 'Comedy', 2021, 'Craig Brewer', 5.3, 110),
(103, 'Without Remorse', 'Prime', 'Action/Thriller', 2021, 'Stefano Sollima', 5.8, 109),
(104, 'Borat Subsequent Moviefilm', 'Prime', 'Comedy', 2020, 'Jason Woliner', 6.6, 95),
(105, 'The Boys in the Boat', 'Prime', 'Biography/Drama', 2023, 'George Clooney', 7.0, 124),
(106, 'Road House', 'Prime', 'Action/Thriller', 2024, 'Doug Liman', 6.2, 121),
(107, 'Air', 'Prime', 'Biography/Drama', 2023, 'Ben Affleck', 7.4, 112),
(108, 'Saltburn', 'Prime', 'Comedy/Thriller', 2023, 'Emerald Fennell', 7.1, 131),
(109, 'Sound of Metal', 'Prime', 'Drama/Music', 2019, 'Darius Marder', 7.7, 120),
(110, 'One Night in Miami...', 'Prime', 'Drama', 2020, 'Regina King', 7.1, 114),
(111, 'The Big Sick', 'Prime', 'Comedy/Romance', 2017, 'Michael Showalter', 7.5, 120),
(112, 'Manchester by the Sea', 'Prime', 'Drama', 2016, 'Kenneth Lonergan', 7.8, 137),
(113, 'Beautiful Boy', 'Prime', 'Biography/Drama', 2018, 'Felix van Groeningen', 7.3, 120),
(114, 'Suspiria', 'Prime', 'Horror/Mystery', 2018, 'Luca Guadagnino', 6.7, 152),
(115, 'Being the Ricardos', 'Prime', 'Biography/Drama', 2021, 'Aaron Sorkin', 6.5, 131),
(116, 'Samaritan', 'Prime', 'Action/Fantasy', 2022, 'Julius Avery', 5.7, 102),
(117, 'The Tender Bar', 'Prime', 'Biography/Drama', 2021, 'George Clooney', 6.7, 106),
(118, 'Cassandro', 'Prime', 'Biography/Drama', 2023, 'Roger Ross Williams', 6.8, 107),
(119, 'Foe', 'Prime', 'Sci-Fi/Thriller', 2023, 'Garth Davis', 5.3, 110),
(120, 'Candy Cane Lane', 'Prime', 'Comedy/Fantasy', 2023, 'Reginald Hudlin', 5.6, 119),
(121, 'Role Play', 'Prime', 'Action/Comedy', 2024, 'Thomas Vincent', 5.5, 100),
(122, 'The Idea of You', 'Prime', 'Romance/Drama', 2024, 'Michael Showalter', 6.4, 115),
(123, 'Ricky Stanicky', 'Prime', 'Comedy', 2024, 'Peter Farrelly', 6.1, 113),
(124, 'Upgraded', 'Prime', 'Romance/Comedy', 2024, 'Carlson Young', 6.1, 104),
(125, 'Bottoms', 'Prime', 'Comedy', 2023, 'Emma Seligman', 6.8, 91),
(126, 'Creed III', 'Prime', 'Drama/Sports', 2023, 'Michael B. Jordan', 6.7, 116),
(127, 'Dungeons & Dragons: Honor Among Thieves', 'Prime', 'Action/Fantasy', 2023, 'John Francis Daley', 7.3, 134),
(128, 'Top Gun: Maverick', 'Prime', 'Action/Drama', 2022, 'Joseph Kosinski', 8.3, 130),
(129, 'Everything Everywhere All at Once', 'Prime', 'Action/Adventure', 2022, 'Daniel Kwan', 7.8, 139),
(130, 'The Batman', 'Prime', 'Action/Crime', 2022, 'Matt Reeves', 7.8, 176),
(131, 'Dune', 'Prime', 'Action/Adventure', 2021, 'Denis Villeneuve', 8.0, 155),
(132, 'The Northman', 'Prime', 'Action/Adventure', 2022, 'Robert Eggers', 7.0, 136),
(133, 'Nope', 'Prime', 'Horror/Sci-Fi', 2022, 'Jordan Peele', 6.8, 130),
(134, 'Smile', 'Prime', 'Horror/Mystery', 2022, 'Parker Finn', 6.5, 115),
(135, 'The Black Phone', 'Prime', 'Horror/Thriller', 2021, 'Scott Derrickson', 6.9, 103),
(136, 'X', 'Prime', 'Horror/Mystery', 2022, 'Ti West', 6.6, 105),
(137, 'Pearl', 'Prime', 'Horror/Drama', 2022, 'Ti West', 7.0, 102),
(138, 'Midsommar', 'Prime', 'Horror/Mystery', 2019, 'Ari Aster', 7.1, 148),
(139, 'The Lighthouse', 'Prime', 'Drama/Fantasy', 2019, 'Robert Eggers', 7.4, 109),
(140, 'Knives Out', 'Prime', 'Comedy/Crime', 2019, 'Rian Johnson', 7.9, 130),
(141, 'Ford v Ferrari', 'Prime', 'Action/Biography', 2019, 'James Mangold', 8.1, 152),
(142, '1917', 'Prime', 'Action/Drama', 2019, 'Sam Mendes', 8.2, 119),
(143, 'Joker', 'Prime', 'Crime/Drama', 2019, 'Todd Phillips', 8.4, 122),
(144, 'A Star is Born', 'Prime', 'Drama/Music', 2018, 'Bradley Cooper', 7.6, 136),
(145, 'Bohemian Rhapsody', 'Prime', 'Biography/Drama', 2018, 'Bryan Singer', 7.9, 134),
(146, 'Spider-Man: Into the Spider-Verse', 'Prime', 'Animation/Action', 2018, 'Bob Persichetti', 8.4, 117),
(147, 'The Greatest Showman', 'Prime', 'Biography/Musical', 2017, 'Michael Gracey', 7.5, 105),
(148, 'Arrival', 'Prime', 'Drama/Sci-Fi', 2016, 'Denis Villeneuve', 7.9, 116),
(149, 'Hacksaw Ridge', 'Prime', 'Biography/Drama', 2016, 'Mel Gibson', 8.1, 139),
(150, 'Deadpool', 'Prime', 'Action/Comedy', 2016, 'Tim Miller', 8.0, 108),
(151, 'The Martian', 'Prime', 'Adventure/Sci-Fi', 2015, 'Ridley Scott', 8.0, 144),
(152, 'The Revenant', 'Prime', 'Action/Adventure', 2015, 'Alejandro G. Iñárritu', 8.0, 156),
(153, 'Whiplash', 'Prime', 'Drama/Music', 2014, 'Damien Chazelle', 8.5, 106),
(154, 'Gone Girl', 'Prime', 'Drama/Mystery', 2014, 'David Fincher', 8.1, 149),
(155, 'The Wolf of Wall Street', 'Prime', 'Biography/Comedy', 2013, 'Martin Scorsese', 8.2, 180),
(156, 'Prisoners', 'Prime', 'Crime/Drama', 2013, 'Denis Villeneuve', 8.1, 153),
(157, 'Django Unchained', 'Prime', 'Drama/Western', 2012, 'Quentin Tarantino', 8.4, 165),
(158, 'Silver Linings Playbook', 'Prime', 'Comedy/Drama', 2012, 'David O. Russell', 7.7, 122),
(159, 'The Avengers', 'Prime', 'Action/Sci-Fi', 2012, 'Joss Whedon', 8.0, 143),
(160, 'Drive', 'Prime', 'Action/Drama', 2011, 'Nicolas Winding Refn', 7.8, 100),
(161, 'Black Swan', 'Prime', 'Drama/Thriller', 2010, 'Darren Aronofsky', 8.0, 108),
(162, 'Shutter Island', 'Prime', 'Mystery/Thriller', 2010, 'Martin Scorsese', 8.2, 138),
(163, 'Inglourious Basterds', 'Prime', 'Adventure/Drama', 2009, 'Quentin Tarantino', 8.3, 153),
(164, 'Avatar', 'Prime', 'Action/Adventure', 2009, 'James Cameron', 7.8, 162),
(165, 'Wall-E', 'Prime', 'Animation/Adventure', 2008, 'Andrew Stanton', 8.4, 98),
(166, 'No Country for Old Men', 'Prime', 'Crime/Drama', 2007, 'Joel & Ethan Coen', 8.2, 122),
(167, 'There Will Be Blood', 'Prime', 'Drama', 2007, 'Paul Thomas Anderson', 8.2, 158),
(168, 'Zodiac', 'Prime', 'Crime/Drama', 2007, 'David Fincher', 7.7, 157),
(169, 'The Prestige', 'Prime', 'Drama/Mystery', 2006, 'Christopher Nolan', 8.5, 130),
(170, 'The Departed', 'Prime', 'Crime/Drama', 2006, 'Martin Scorsese', 8.5, 151),
(171, 'V for Vendetta', 'Prime', 'Action/Drama', 2005, 'James McTeigue', 8.1, 132),
(172, 'Batman Begins', 'Prime', 'Action/Crime', 2005, 'Christopher Nolan', 8.2, 140),
(173, 'Eternal Sunshine of the Spotless Mind', 'Prime', 'Drama/Romance', 2004, 'Michel Gondry', 8.3, 108),
(174, 'Kill Bill: Vol. 1', 'Prime', 'Action/Crime', 2003, 'Quentin Tarantino', 8.2, 111),
(175, 'The Lord of the Rings: The Return of the King', 'Prime', 'Action/Adventure', 2003, 'Peter Jackson', 9.0, 201),
(176, 'Catch Me If You Can', 'Prime', 'Biography/Crime', 2002, 'Steven Spielberg', 8.1, 141),
(177, 'A Beautiful Mind', 'Prime', 'Biography/Drama', 2001, 'Ron Howard', 8.2, 135),
(178, 'Snatch', 'Prime', 'Comedy/Crime', 2000, 'Guy Ritchie', 8.2, 102),
(179, 'American Psycho', 'Prime', 'Crime/Drama', 2000, 'Mary Harron', 7.6, 101),
(180, 'The Sixth Sense', 'Prime', 'Drama/Mystery', 1999, 'M. Night Shyamalan', 8.2, 107),
(181, 'Saving Private Ryan', 'Prime', 'Drama/War', 1998, 'Steven Spielberg', 8.6, 169),
(182, 'The Truman Show', 'Prime', 'Comedy/Drama', 1998, 'Peter Weir', 8.2, 103),
(183, 'Good Will Hunting', 'Prime', 'Drama/Romance', 1997, 'Gus Van Sant', 8.3, 126),
(184, 'Fargo', 'Prime', 'Crime/Drama', 1996, 'Joel & Ethan Coen', 8.1, 98),
(185, 'Heat', 'Prime', 'Action/Crime', 1995, 'Michael Mann', 8.3, 170),
(186, 'Toy Story', 'Prime', 'Animation/Adventure', 1995, 'John Lasseter', 8.3, 81),
(187, 'Leon: The Professional', 'Prime', 'Action/Crime', 1994, 'Luc Besson', 8.5, 110),
(188, 'The Lion King', 'Prime', 'Animation/Adventure', 1994, 'Roger Allers', 8.5, 88),
(189, 'Tombstone', 'Prime', 'Action/Western', 1993, 'George P. Cosmatos', 7.8, 130),
(190, 'Reservoir Dogs', 'Prime', 'Crime/Thriller', 1992, 'Quentin Tarantino', 8.3, 99),
(191, 'Terminator 2: Judgment Day', 'Prime', 'Action/Sci-Fi', 1991, 'James Cameron', 8.6, 137),
(192, 'The Silence of the Lambs', 'Prime', 'Crime/Drama', 1991, 'Jonathan Demme', 8.6, 118),
(193, 'Die Hard', 'Prime', 'Action/Thriller', 1988, 'John McTiernan', 8.2, 132),
(194, 'The Princess Bride', 'Prime', 'Adventure/Family', 1987, 'Rob Reiner', 8.0, 98),
(195, 'Aliens', 'Prime', 'Action/Sci-Fi', 1986, 'James Cameron', 8.4, 137),
(196, 'Back to the Future', 'Prime', 'Adventure/Comedy', 1985, 'Robert Zemeckis', 8.5, 116),
(197, 'The Terminator', 'Prime', 'Action/Sci-Fi', 1984, 'James Cameron', 8.1, 107),
(198, 'Scarface', 'Prime', 'Crime/Drama', 1983, 'Brian De Palma', 8.3, 170),
(199, 'Blade Runner', 'Prime', 'Action/Sci-Fi', 1982, 'Ridley Scott', 8.1, 117),
(200, 'Alien', 'Prime', 'Horror/Sci-Fi', 1979, 'Ridley Scott', 8.5, 117);

-- 1. View ONLY Amazon Prime movies
SELECT title, genre, release_year 
FROM streaming_catalog 
WHERE platform = 'Prime';

-- 2. Compare the total number of movies available on each platform
SELECT platform, COUNT(*) AS total_movies 
FROM streaming_catalog 
GROUP BY platform;

-- 3. Compare the Average IMDb Rating between Netflix and Prime
SELECT platform, AVG(imdb_rating) AS average_rating 
FROM streaming_catalog 
GROUP BY platform;

-- 4. Find movies that have "Action" in the genre, specifically on Netflix
SELECT title, imdb_rating 
FROM streaming_catalog 
WHERE platform = 'Netflix' AND genre LIKE '%Action%'
ORDER BY imdb_rating DESC;

-- ---------------------------------------------------------
-- B. TOP LISTS & RANKINGS
-- ---------------------------------------------------------

-- 5. Find the Top 10 highest-rated movies across BOTH platforms
SELECT title, platform, imdb_rating 
FROM streaming_catalog 
ORDER BY imdb_rating DESC 
LIMIT 10;

-- 6. Find the newest movies added to Prime (Released in 2023 or 2024)
SELECT title, release_year, imdb_rating
FROM streaming_catalog
WHERE platform = 'Prime' AND release_year >= 2023
ORDER BY release_year DESC;

-- ---------------------------------------------------------
-- C. ADVANCED SEARCHING & AGGREGATION
-- ---------------------------------------------------------

-- 7. Find directors who have movies on BOTH platforms (or multiple entries)
SELECT director, COUNT(*) as total_films, MAX(imdb_rating) as best_rating
FROM streaming_catalog
GROUP BY director
HAVING COUNT(*) > 1
ORDER BY total_films DESC;

-- 8. Find all movies longer than 2.5 hours (150 mins) across both platforms
SELECT title, platform, duration_mins 
FROM streaming_catalog 
WHERE duration_mins >= 150 
ORDER BY duration_mins DESC;

-- 9. Find the best movie released in each specific year (using a Subquery)
SELECT release_year, title, imdb_rating, platform
FROM streaming_catalog s1
WHERE imdb_rating = (
    SELECT MAX(imdb_rating) 
    FROM streaming_catalog s2 
    WHERE s1.release_year = s2.release_year
)
ORDER BY release_year DESC;

-- ---------------------------------------------------------
-- D. DATA FORMATTING (CASE STATEMENTS)
-- ---------------------------------------------------------

-- 10. Categorize movies by their critical reception
SELECT title, platform, imdb_rating,
    CASE 
        WHEN imdb_rating >= 8.5 THEN 'Masterpiece'
        WHEN imdb_rating BETWEEN 7.5 AND 8.4 THEN 'Great'
        WHEN imdb_rating BETWEEN 6.0 AND 7.4 THEN 'Good/Average'
        ELSE 'Poor'
    END AS critical_reception
FROM streaming_catalog
ORDER BY imdb_rating DESC;