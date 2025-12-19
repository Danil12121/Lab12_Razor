CREATE TABLE IF NOT EXISTS "Drivers" (
    "Id" SERIAL PRIMARY KEY,
    "FullName" character varying(100) NOT NULL,
    "PhoneNumber" character varying(20) NOT NULL,
    "LicenseNumber" character varying(50) NOT NULL,
    "HireDate" timestamp without time zone NOT NULL,
    "Salary" numeric(18,2) NOT NULL,
    "Status" integer NOT NULL
);

CREATE TABLE IF NOT EXISTS "Cars" (
    "Id" SERIAL PRIMARY KEY,
    "LicensePlate" character varying(20) NOT NULL,
    "Model" character varying(50) NOT NULL,
    "Brand" character varying(50) NOT NULL,
    "Year" integer NOT NULL,
    "Type" integer NOT NULL,
    "Mileage" numeric(18,2) NOT NULL,
    "LastMaintenanceDate" timestamp without time zone NOT NULL,
    "IsAvailable" boolean NOT NULL
);

CREATE TABLE IF NOT EXISTS "Trips" (
    "Id" SERIAL PRIMARY KEY,
    "DriverId" integer NOT NULL,
    "CarId" integer NOT NULL,
    "StartLocation" character varying(200) NOT NULL,
    "EndLocation" character varying(200) NOT NULL,
    "StartTime" timestamp without time zone NOT NULL,
    "EndTime" timestamp without time zone,
    "Distance" numeric(18,2) NOT NULL,
    "Price" numeric(18,2) NOT NULL,
    "Status" integer NOT NULL,
    CONSTRAINT "FK_Trips_Drivers_DriverId" FOREIGN KEY ("DriverId") REFERENCES "Drivers" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Trips_Cars_CarId" FOREIGN KEY ("CarId") REFERENCES "Cars" ("Id") ON DELETE RESTRICT
);