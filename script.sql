-- -----------------------------------------------------
-- Скрипт создания базы данных и начальных данных
-- -----------------------------------------------------

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- -----------------------------------------------------
-- Схема addressbookdb
-- -----------------------------------------------------
DROP SCHEMA IF EXISTS `addressbookdb`;
CREATE SCHEMA IF NOT EXISTS `addressbookdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `addressbookdb`;

-- -----------------------------------------------------
-- Таблица users
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `users` (
  `UserId` INT NOT NULL AUTO_INCREMENT,
  `Username` VARCHAR(50) NOT NULL,
  `PasswordHash` VARCHAR(255) NOT NULL,
  `FullName` VARCHAR(100) NOT NULL,
  `Role` ENUM('Admin','User') NOT NULL DEFAULT 'User',
  `CreatedAt` DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`UserId`),
  UNIQUE INDEX `Username` (`Username` ASC)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------
-- Таблица employees
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `employees` (
  `EmployeeId` INT NOT NULL AUTO_INCREMENT,
  `Organization` VARCHAR(100) NOT NULL,
  `LastName` VARCHAR(50) NOT NULL,
  `FirstName` VARCHAR(50) NOT NULL,
  `MiddleName` VARCHAR(50) NULL DEFAULT NULL,
  `Position` VARCHAR(100) NULL DEFAULT NULL,
  `Email` VARCHAR(100) NULL DEFAULT NULL,
  `WorkPhone` VARCHAR(20) NULL DEFAULT NULL,
  `HomePhone` VARCHAR(20) NULL DEFAULT NULL,
  `MobilePhone` VARCHAR(20) NULL DEFAULT NULL,
  `Address` VARCHAR(200) NULL DEFAULT NULL,
  `City` VARCHAR(50) NULL DEFAULT NULL,
  `Region` VARCHAR(50) NULL DEFAULT NULL,
  `PostalCode` VARCHAR(10) NULL DEFAULT NULL,
  `Country` VARCHAR(50) NULL DEFAULT 'Россия',
  `WebPage` VARCHAR(200) NULL DEFAULT NULL,
  `Notes` TEXT NULL DEFAULT NULL,
  `CreatedBy` INT NULL DEFAULT NULL,
  `CreatedAt` DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`EmployeeId`),
  INDEX `CreatedBy` (`CreatedBy` ASC),
  CONSTRAINT `employees_ibfk_1`
    FOREIGN KEY (`CreatedBy`)
    REFERENCES `users` (`UserId`)
    ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------
-- Таблица orders
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `orders` (
  `OrderId` INT NOT NULL AUTO_INCREMENT,
  `EmployeeId` INT NOT NULL,
  `CustomerId` INT NULL DEFAULT NULL,
  `OrderDate` DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
  `ShipDate` DATETIME NULL DEFAULT NULL,
  `Recipient` VARCHAR(100) NULL DEFAULT NULL,
  `ShipAddress` VARCHAR(200) NULL DEFAULT NULL,
  `ShipCity` VARCHAR(50) NULL DEFAULT NULL,
  `ShipRegion` VARCHAR(50) NULL DEFAULT NULL,
  `ShipPostalCode` VARCHAR(10) NULL DEFAULT NULL,
  `ShipCountry` VARCHAR(50) NULL DEFAULT 'Россия',
  `Freight` DECIMAL(10,2) NULL DEFAULT '0.00',
  `PaymentType` VARCHAR(50) NULL DEFAULT NULL,
  `PaymentDate` DATETIME NULL DEFAULT NULL,
  `Notes` TEXT NULL DEFAULT NULL,
  PRIMARY KEY (`OrderId`),
  INDEX `idx_orders_employee` (`EmployeeId` ASC),
  CONSTRAINT `orders_ibfk_1`
    FOREIGN KEY (`EmployeeId`)
    REFERENCES `employees` (`EmployeeId`)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------
-- Начальные пользователи
-- -----------------------------------------------------
INSERT INTO users (Username, PasswordHash, FullName, Role)
VALUES ('admin', '1234', 'Администратор', 'Admin');

-- -----------------------------------------------------
-- Начальные сотрудники
-- -----------------------------------------------------
INSERT INTO employees 
(Organization, LastName, FirstName, MiddleName, Position, Email, WorkPhone, HomePhone, MobilePhone, Address, City, Region, PostalCode, Country, WebPage, Notes, CreatedBy)
VALUES
('ООО Рога и Копыта', 'Иванов', 'Иван', 'Иванович', 'Менеджер', 'ivanov@example.com', '+7 495 111-22-33', '+7 495 111-22-34', '+7 912 345-67-89', 'ул. Ленина, д.1', 'Москва', 'Московская обл.', '101000', 'Россия', 'http://example.com', 'Главный менеджер', 1),
('ЗАО Прогресс', 'Петров', 'Пётр', 'Петрович', 'Инженер', 'petrov@example.com', '+7 495 222-33-44', '+7 495 222-33-45', '+7 913 234-56-78', 'ул. Советская, д.2', 'Санкт-Петербург', 'Ленинградская обл.', '191000', 'Россия', 'http://example.org', 'Ведущий инженер', 1),
('ООО Альфа', 'Сидоров', 'Сидор', 'Сидорович', 'Бухгалтер', 'sidorov@example.com', '+7 495 333-44-55', '+7 495 333-44-56', '+7 914 123-45-67', 'пр-т Мира, д.3', 'Казань', 'Республика Татарстан', '420000', 'Россия', 'http://example.net', 'Бухгалтер отдела продаж', 1),
('АО Бета', 'Кузнецов', 'Алексей', 'Николаевич', 'Директор', 'kuznetsov@example.com', '+7 495 444-55-66', '+7 495 444-55-67', '+7 915 987-65-43', 'ул. Пушкина, д.4', 'Новосибирск', 'Новосибирская обл.', '630000', 'Россия', 'http://beta.ru', 'Руководитель компании', 1);

SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;
USE addressbookdb;
