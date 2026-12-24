-- Run after "Create Doctor.sql", while the table is empty
EXEC sp_rename 'DOCTOR.Password', 'PasswordHash', 'COLUMN';

ALTER TABLE DOCTOR
ADD UserName				VARCHAR(256),
	NormalizedUserName		VARCHAR(256),
	NormalizedEmail			VARCHAR(256),
	EmailConfirmed			BIT NOT NULL,
	SecurityStamp			VARCHAR(MAX),
	ConcurrencyStamp		VARCHAR(MAX),
	PhoneNumber				VARCHAR(256),
	PhoneNumberConfirmed	BIT NOT NULL,
	TwoFactorEnabled		BIT NOT NULL,
	LockoutEnd				DATETIMEOFFSET,
	LockoutEnabled			BIT NOT NULL,
	AccessFailedCount		INT NOT NULL;
