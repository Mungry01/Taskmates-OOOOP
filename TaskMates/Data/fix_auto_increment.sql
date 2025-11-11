-- Fix auto-increment to start at 1 and remove any records with ID 0
-- Run this script in phpMyAdmin to fix the auto-increment issue

USE taskmates;

-- Delete any records with ID 0 (if they exist)
DELETE FROM ideasdb WHERE IdeasID = 0;
DELETE FROM eventsdb WHERE EventsID = 0;
DELETE FROM profiledb WHERE ProfileID = 0;
DELETE FROM commentsdb WHERE CommentsID = 0;

-- Get the maximum ID from each table and set auto-increment to the next value
-- If table is empty, set to 1; otherwise set to max + 1
SET @max_ideas = (SELECT COALESCE(MAX(IdeasID), 0) FROM ideasdb);
SET @max_events = (SELECT COALESCE(MAX(EventsID), 0) FROM eventsdb);
SET @max_profiles = (SELECT COALESCE(MAX(ProfileID), 0) FROM profiledb);
SET @max_comments = (SELECT COALESCE(MAX(CommentsID), 0) FROM commentsdb);

-- Reset auto-increment to start at the next available ID (or 1 if table is empty)
SET @next_ideas = IF(@max_ideas = 0, 1, @max_ideas + 1);
SET @next_events = IF(@max_events = 0, 1, @max_events + 1);
SET @next_profiles = IF(@max_profiles = 0, 1, @max_profiles + 1);
SET @next_comments = IF(@max_comments = 0, 1, @max_comments + 1);

ALTER TABLE ideasdb AUTO_INCREMENT = @next_ideas;
ALTER TABLE eventsdb AUTO_INCREMENT = @next_events;
ALTER TABLE profiledb AUTO_INCREMENT = @next_profiles;
ALTER TABLE commentsdb AUTO_INCREMENT = @next_comments;

-- Verify the auto-increment values
SELECT 
    TABLE_NAME,
    AUTO_INCREMENT
FROM 
    information_schema.TABLES
WHERE 
    TABLE_SCHEMA = 'taskmates'
    AND TABLE_NAME IN ('ideasdb', 'eventsdb', 'profiledb', 'commentsdb');

