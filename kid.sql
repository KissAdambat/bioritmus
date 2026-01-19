-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Jan 19. 12:15
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `names`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `kid`
--

CREATE TABLE `kid` (
  `ID` bigint(255) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Gender` enum('male','female') NOT NULL,
  `BirhtDate` date NOT NULL,
  `physics` int(11) NOT NULL,
  `feelings` int(11) NOT NULL,
  `mentally` int(11) NOT NULL,
  `Time` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `kid`
--

INSERT INTO `kid` (`ID`, `Name`, `Gender`, `BirhtDate`, `physics`, `feelings`, `mentally`, `Time`) VALUES
(1, 'Dolorita', 'female', '2009-02-28', 65, 60, 51, '2026-01-19 11:10:48'),
(2, 'J�k�', 'male', '2009-02-28', 65, 60, 51, '2026-01-19 11:11:27');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `kid`
--
ALTER TABLE `kid`
  ADD PRIMARY KEY (`ID`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `kid`
--
ALTER TABLE `kid`
  MODIFY `ID` bigint(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
