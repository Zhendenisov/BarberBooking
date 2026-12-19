CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

CREATE TABLE "Service" (
    "Id" uuid NOT NULL,
    "Title" character varying(150) NOT NULL,
    "Description" character varying(500),
    "Price" numeric(10,2) NOT NULL,
    "DurationMinutes" integer NOT NULL,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_Service" PRIMARY KEY ("Id")
);

CREATE TABLE "User" (
    "Id" uuid NOT NULL,
    "FullName" character varying(150) NOT NULL,
    "Email" character varying(256) NOT NULL,
    "Phone" character varying(30) NOT NULL,
    "PasswordHash" character varying(255) NOT NULL,
    "Role" character varying(30) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_User" PRIMARY KEY ("Id")
);

CREATE TABLE "Barber" (
    "Id" uuid NOT NULL,
    "Specialization" character varying(100) NOT NULL,
    "ExperienceYears" integer NOT NULL,
    "WorkDayStart" character varying(10) NOT NULL,
    "WorkDayEnd" character varying(10) NOT NULL,
    "IsActive" boolean NOT NULL,
    "UserID" uuid NOT NULL,
    CONSTRAINT "PK_Barber" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Barber_User_UserID" FOREIGN KEY ("UserID") REFERENCES "User" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "Appointment" (
    "Id" uuid NOT NULL,
    "StartTime" timestamp with time zone NOT NULL,
    "EndTime" timestamp with time zone NOT NULL,
    "TotalPrice" numeric(10,2) NOT NULL,
    "Status" character varying(30) NOT NULL,
    "Comment" character varying(500),
    "ClientID" uuid NOT NULL,
    "BarberID" uuid NOT NULL,
    "ServiceID" uuid NOT NULL,
    CONSTRAINT "PK_Appointment" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Appointment_Barber_BarberID" FOREIGN KEY ("BarberID") REFERENCES "Barber" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Appointment_Service_ServiceID" FOREIGN KEY ("ServiceID") REFERENCES "Service" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Appointment_User_ClientID" FOREIGN KEY ("ClientID") REFERENCES "User" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "BarberService" (
    "BarberID" uuid NOT NULL,
    "ServiceID" uuid NOT NULL,
    CONSTRAINT "PK_BarberService" PRIMARY KEY ("BarberID", "ServiceID"),
    CONSTRAINT "FK_BarberService_Barber_BarberID" FOREIGN KEY ("BarberID") REFERENCES "Barber" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_BarberService_Service_ServiceID" FOREIGN KEY ("ServiceID") REFERENCES "Service" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Review" (
    "Id" uuid NOT NULL,
    "Rating" integer NOT NULL,
    "Comment" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "AppointmentID" uuid NOT NULL,
    "ClientID" uuid NOT NULL,
    "BarberID" uuid NOT NULL,
    CONSTRAINT "PK_Review" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Review_Appointment_AppointmentID" FOREIGN KEY ("AppointmentID") REFERENCES "Appointment" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Review_Barber_BarberID" FOREIGN KEY ("BarberID") REFERENCES "Barber" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Review_User_ClientID" FOREIGN KEY ("ClientID") REFERENCES "User" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_Appointment_BarberID" ON "Appointment" ("BarberID");

CREATE INDEX "IX_Appointment_ClientID" ON "Appointment" ("ClientID");

CREATE INDEX "IX_Appointment_ServiceID" ON "Appointment" ("ServiceID");

CREATE INDEX "IX_Appointment_StartTime" ON "Appointment" ("StartTime");

CREATE UNIQUE INDEX "IX_Barber_UserID" ON "Barber" ("UserID");

CREATE INDEX "IX_BarberService_ServiceID" ON "BarberService" ("ServiceID");

CREATE UNIQUE INDEX "IX_Review_AppointmentID" ON "Review" ("AppointmentID");

CREATE INDEX "IX_Review_BarberID" ON "Review" ("BarberID");

CREATE INDEX "IX_Review_ClientID" ON "Review" ("ClientID");

CREATE UNIQUE INDEX "IX_User_Email" ON "User" ("Email");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219105017_InitialCreate', '8.0.11');

COMMIT;

