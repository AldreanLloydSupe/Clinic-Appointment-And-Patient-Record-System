CREATE DATABASE IF NOT EXISTS clinic_app
	CHARACTER SET utf8mb4
	COLLATE utf8mb4_unicode_ci;

USE clinic_app;

CREATE TABLE IF NOT EXISTS patients (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	patient_code VARCHAR(50) NOT NULL,
	first_name VARCHAR(100) NOT NULL,
	last_name VARCHAR(100) NOT NULL,
	email VARCHAR(255) NULL,
	phone VARCHAR(50) NULL,
	date_of_birth DATE NULL,
	address VARCHAR(500) NULL,
	password_hash VARCHAR(255) NULL,
	is_active TINYINT(1) NOT NULL DEFAULT 1,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	UNIQUE KEY uq_patients_patient_code (patient_code),
	UNIQUE KEY uq_patients_email (email)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS appointments (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	patient_id BIGINT UNSIGNED NULL,
	patient_name VARCHAR(200) NOT NULL,
	provider VARCHAR(200) NOT NULL,
	appointment_type VARCHAR(100) NOT NULL,
	appointment_date DATE NOT NULL,
	appointment_time VARCHAR(20) NOT NULL,
	reason VARCHAR(1000) NULL,
	status ENUM('Requested', 'Approved', 'Scheduled', 'Checked in', 'Completed', 'Cancelled', 'No-show') NOT NULL DEFAULT 'Requested',
	cancellation_reason VARCHAR(1000) NULL,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	KEY ix_appointments_patient_id (patient_id),
	KEY ix_appointments_date_status (appointment_date, status),
	CONSTRAINT fk_appointments_patient FOREIGN KEY (patient_id) REFERENCES patients(id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS visits (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	appointment_id BIGINT UNSIGNED NOT NULL,
	patient_id BIGINT UNSIGNED NULL,
	provider VARCHAR(200) NULL,
	visit_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	status ENUM('Scheduled', 'Checked in', 'In consultation', 'Completed', 'Cancelled', 'No-show') NOT NULL DEFAULT 'Scheduled',
	completed_at DATETIME NULL,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	UNIQUE KEY uq_visits_appointment_id (appointment_id),
	KEY ix_visits_patient_id (patient_id),
	CONSTRAINT fk_visits_appointment FOREIGN KEY (appointment_id) REFERENCES appointments(id) ON DELETE RESTRICT ON UPDATE CASCADE,
	CONSTRAINT fk_visits_patient FOREIGN KEY (patient_id) REFERENCES patients(id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS visit_notes (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	visit_id BIGINT UNSIGNED NOT NULL,
	chief_complaint TEXT NULL,
	observations TEXT NULL,
	diagnosis TEXT NULL,
	treatment_plan TEXT NULL,
	notes TEXT NULL,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	UNIQUE KEY uq_visit_notes_visit_id (visit_id),
	CONSTRAINT fk_visit_notes_visit FOREIGN KEY (visit_id) REFERENCES visits(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS invoices (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	visit_id BIGINT UNSIGNED NOT NULL,
	invoice_number VARCHAR(50) NOT NULL,
	status ENUM('Unpaid', 'Partially Paid', 'Paid', 'Cancelled') NOT NULL DEFAULT 'Unpaid',
	invoice_date DATE NOT NULL,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	UNIQUE KEY uq_invoices_visit_id (visit_id),
	UNIQUE KEY uq_invoices_invoice_number (invoice_number),
	CONSTRAINT fk_invoices_visit FOREIGN KEY (visit_id) REFERENCES visits(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS invoice_items (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	invoice_id BIGINT UNSIGNED NOT NULL,
	description VARCHAR(255) NOT NULL,
	quantity DECIMAL(10,2) NOT NULL DEFAULT 1.00,
	unit_price DECIMAL(12,2) NOT NULL DEFAULT 0.00,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	KEY ix_invoice_items_invoice_id (invoice_id),
	CONSTRAINT fk_invoice_items_invoice FOREIGN KEY (invoice_id) REFERENCES invoices(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS payments (
	id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
	invoice_id BIGINT UNSIGNED NOT NULL,
	amount DECIMAL(12,2) NOT NULL,
	payment_date DATE NOT NULL,
	method ENUM('Cash', 'Card', 'Insurance', 'Other') NOT NULL,
	created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (id),
	KEY ix_payments_invoice_id (invoice_id),
	CONSTRAINT fk_payments_invoice FOREIGN KEY (invoice_id) REFERENCES invoices(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;
