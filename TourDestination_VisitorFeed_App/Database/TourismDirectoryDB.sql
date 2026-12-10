-- ============================================================================
-- Tourist Destination Directory & Visitor Feedback
-- MySQL Database Schema & Seed Script (TourismDirectoryDB)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS `TourismDirectoryDB`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `TourismDirectoryDB`;

-- ----------------------------------------------------------------------------
-- 1. Users Table
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `Users` (
    `UserId` INT NOT NULL AUTO_INCREMENT,
    `Username` VARCHAR(50) NOT NULL,
    `PasswordHash` VARCHAR(255) NOT NULL,
    `FullName` VARCHAR(100) NOT NULL,
    `Role` ENUM('Admin', 'Visitor') NOT NULL DEFAULT 'Visitor',
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`UserId`),
    UNIQUE KEY `UX_Users_Username` (`Username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 2. Destinations Table
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `Destinations` (
    `DestinationId` INT NOT NULL AUTO_INCREMENT,
    `Name` VARCHAR(120) NOT NULL,
    `Category` VARCHAR(60) NOT NULL,
    `Location` VARCHAR(150) NOT NULL,
    `EntryFee` DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    `OpeningHours` VARCHAR(80) NOT NULL,
    `Description` TEXT NULL,
    `ImagePath` VARCHAR(500) NULL,
    `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `UpdatedAt` DATETIME NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`DestinationId`),
    INDEX `IX_Destinations_Category` (`Category`),
    INDEX `IX_Destinations_IsActive` (`IsActive`),
    INDEX `IX_Destinations_Name_Location` (`Name`, `Location`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- Note on Users Seeding:
-- The application automatically seeds 'admin' (Admin@123) and 'visitor'
-- (Visitor@123) with salted PBKDF2-SHA256 hashes on startup if Users is empty.
-- ----------------------------------------------------------------------------

-- ----------------------------------------------------------------------------
-- 3. Sample Destinations (Seeded only if table is empty)
-- ----------------------------------------------------------------------------
INSERT INTO `Destinations` (`Name`, `Category`, `Location`, `EntryFee`, `OpeningHours`, `Description`, `ImagePath`, `IsActive`)
SELECT * FROM (
    SELECT 'White Beach Boracay' AS Name, 'Beach' AS Category, 'Malay, Aklan' AS Location, 0.00 AS EntryFee, '05:00 AM - 10:00 PM' AS OpeningHours,
           'World-famous powdery white sand coastline with crystal-clear turquoise waters, sunset sailing, and vibrant beachfront dining.' AS Description,
           NULL AS ImagePath, 1 AS IsActive
    UNION ALL
    SELECT 'Mt. Pulag National Park', 'Mountain', 'Bokod, Benguet', 175.00, '04:00 AM - 05:00 PM',
           'Luzon''s highest peak renowned for its dramatic sea of clouds at sunrise, mossy pine forests, and dwarf bamboo grasslands.',
           NULL, 1
    UNION ALL
    SELECT 'Intramuros Walled City', 'Heritage', 'Manila, Metro Manila', 75.00, '08:00 AM - 06:00 PM',
           'Historic 16th-century Spanish colonial fortress featuring cobblestone streets, Fort Santiago, and San Agustin Church.',
           NULL, 1
    UNION ALL
    SELECT 'Rizal Park (Luneta)', 'Park', 'Ermita, Manila', 0.00, '05:00 AM - 09:00 PM',
           'Expansive urban heritage park with landscaped gardens, open-air lawns, musical fountains, and the Rizal Monument.',
           NULL, 1
    UNION ALL
    SELECT 'Kawasan Falls', 'Waterfall', 'Badian, Cebu', 45.00, '06:00 AM - 05:00 PM',
           'Multi-tiered turquoise cascade nestled in lush tropical jungle, popular for swimming, bamboo rafting, and canyoneering.',
           NULL, 1
    UNION ALL
    SELECT 'BGC High Street', 'City', 'Taguig, Metro Manila', 0.00, '06:00 AM - 11:00 PM',
           'Modern walkable lifestyle district featuring public art installations, boutique cafes, green parks, and weekend markets.',
           NULL, 1
) AS seed
WHERE NOT EXISTS (SELECT 1 FROM `Destinations` LIMIT 1);
