-- MySQL Workbench Forward Engineering

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- -----------------------------------------------------
-- Schema Ping-Pong
-- -----------------------------------------------------

-- -----------------------------------------------------
-- Schema Ping-Pong
-- -----------------------------------------------------
CREATE SCHEMA IF NOT EXISTS `Ping-Pong` DEFAULT CHARACTER SET utf8 ;
USE `Ping-Pong` ;

-- -----------------------------------------------------
-- Table `Ping-Pong`.`Joueur`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `Ping-Pong`.`Joueur` (
  `IdJoueur` INT NOT NULL AUTO_INCREMENT,
  `Nom` VARCHAR(45) NOT NULL,
  `Pseudonyme` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`IdJoueur`))
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Ping-Pong`.`Partie`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `Ping-Pong`.`Partie` (
  `IdPartie` INT NOT NULL AUTO_INCREMENT,
  `IdJoueur` INT NOT NULL,
  `Niveau` INT NOT NULL,
  `Score` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`IdPartie`),
  INDEX `fk_JoueurPartie_idx` (`IdJoueur` ASC) VISIBLE,
  CONSTRAINT `fk_JoueurPartie`
    FOREIGN KEY (`IdJoueur`)
    REFERENCES `Ping-Pong`.`Joueur` (`IdJoueur`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;
