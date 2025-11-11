-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 10, 2025 at 05:33 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";

--
-- Database: `taskmates`
--

-- --------------------------------------------------------

--
-- Table structure for table `eventsdb`
--

CREATE TABLE IF NOT EXISTS `eventsdb` (
  `EventsID` int(100) NOT NULL AUTO_INCREMENT,
  `EventsTitle` varchar(100) NOT NULL,
  `EventsDescription` varchar(100) NOT NULL,
  `EventsAuthor` varchar(100) NOT NULL,
  `EventsCreatedDate` date NOT NULL,
  `EventsProposedDate` date DEFAULT NULL,
  `EventsParticipants` int(100) NOT NULL,
  `EventsLikes` int(100) NOT NULL,
  `EventsStatus` int(100) NOT NULL,
  `EventsEndorsedBy` varchar(100) NOT NULL,
  `EventsIsEndorsed` tinyint(1) NOT NULL,
  `EventsCommentIDs` int(100) NOT NULL,
  `EventsLikedBy` varchar(100) NOT NULL,
  `EventsIsFacultyChosen` tinyint(1) NOT NULL,
  PRIMARY KEY (`EventsID`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `ideasdb`
--

CREATE TABLE IF NOT EXISTS `ideasdb` (
  `IdeasID` int(50) NOT NULL AUTO_INCREMENT,
  `IdeasTitle` varchar(100) NOT NULL,
  `IdeasDescription` varchar(100) NOT NULL,
  `IdeasCourse` varchar(50) NOT NULL,
  `IdeasAuthor` varchar(100) NOT NULL,
  `IdeasCreatedDate` date NOT NULL,
  `IdeasLikes` int(100) NOT NULL,
  `IdeasVolunteers` int(100) NOT NULL,
  `IdeaEndorsedBy` varchar(100) NOT NULL,
  `IdeasIsEndorsed` tinyint(1) NOT NULL,
  `IdeasCommentID` int(50) NOT NULL,
  `IdeasLikedby` varchar(50) NOT NULL,
  `IdeasVolunteeredBy` varchar(50) NOT NULL,
  `IdeasImages` varchar(50) NOT NULL,
  PRIMARY KEY (`IdeasID`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `profiledb`
--

CREATE TABLE IF NOT EXISTS `profiledb` (
  `ProfileID` int(100) NOT NULL AUTO_INCREMENT,
  `ProfileUsername` varchar(100) NOT NULL,
  `ProfilePassword` varchar(100) NOT NULL,
  `ProfileName` varchar(100) NOT NULL,
  `ProfileEmail` varchar(100) NOT NULL,
  `ProfileRole` varchar(100) NOT NULL,
  `ProfilePosition` varchar(100) NOT NULL,
  `ProfileDateJoined` date NOT NULL,
  `ProfileSubmittedIdeaIDs` varchar(100) NOT NULL,
  `ProfileSubmittedEventIDs` varchar(100) NOT NULL,
  `ProfileVolunteerHistory` varchar(100) NOT NULL,
  `ProfileEndorsedIdeaIDs` varchar(100) NOT NULL,
  `ProfileEndorsedEventIDs` varchar(100) NOT NULL,
  `ProfileTotalEventsManaged` int(100) NOT NULL,
  `ProfileTotalIdeasManaged` int(100) NOT NULL,
  PRIMARY KEY (`ProfileID`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `commentsdb`
--

CREATE TABLE IF NOT EXISTS `commentsdb` (
  `CommentsID` int(100) NOT NULL AUTO_INCREMENT,
  `CommentsContent` varchar(500) NOT NULL,
  `CommentsAuthorName` varchar(100) NOT NULL,
  `CommentsAuthorRole` varchar(50) NOT NULL,
  `CommentsCreatedDate` datetime NOT NULL,
  `CommentsItemID` varchar(50) NOT NULL,
  `CommentsItemType` varchar(50) NOT NULL,
  PRIMARY KEY (`CommentsID`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

COMMIT;

