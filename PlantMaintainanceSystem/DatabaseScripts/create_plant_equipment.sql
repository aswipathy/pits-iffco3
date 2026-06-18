-- ======================================================================
-- Run this script as PIT_USER (the application schema owner).
-- Connect first:  CONNECT PIT_USER/PIT_USER
-- ======================================================================
CONNECT PIT_USER/PIT_USER;

-- ======================================================================
-- 1. Create the Master Table: PLANT_EQUIPMENT
-- ======================================================================
CREATE TABLE PLANT_EQUIPMENT (
    EQUIPMENT_ID   VARCHAR2(100) NOT NULL,
    EQUIPMENT_NAME VARCHAR2(255) NOT NULL,
    SECTION_ID     NUMBER(10)    NOT NULL,
    CONSTRAINT PK_PLANT_EQUIPMENT PRIMARY KEY (EQUIPMENT_ID),
    CONSTRAINT FK_PLANT_EQUIPMENT_SECTION
        FOREIGN KEY (SECTION_ID)
        REFERENCES PLANT_SECTIONS(SECTION_ID)
);

-- ======================================================================
-- 2. Seed Sample Equipment Data
-- ======================================================================
-- Section 1: Ammonia
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-AMM-001', 'Ammonia Feed Pump A', 1);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-AMM-002', 'Synthesis Gas Compressor', 1);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-AMM-003', 'Condensate Stripper Column', 1);

-- Section 2: Urea
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-URE-101', 'Urea Reactor Stirrer Motor', 2);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-URE-102', 'High-Pressure Carbamate Pump', 2);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-URE-103', 'Prilling Tower Fan B', 2);

-- Section 3: Power Plant
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-PWR-201', 'Steam Turbine Generator 1', 3);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-PWR-202', 'Cooling Water Circulation Pump', 3);

-- Section 4: Water Treatment
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-WTR-301', 'RO Membrane Filtration Skid A', 4);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-WTR-302', 'Clarifier Agitator Drive', 4);

-- Section 5: Utilities
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-UTL-401', 'Auxiliary Boiler Draft Fan', 5);
INSERT INTO PLANT_EQUIPMENT (EQUIPMENT_ID, EQUIPMENT_NAME, SECTION_ID) VALUES ('EQ-UTL-402', 'Instrument Air Dryer Skid', 5);

COMMIT;

-- ======================================================================
-- 3. Alter ISSUES Table to Add Foreign Key Constraint
-- ======================================================================
-- NOTE: Skip this step if existing ISSUES rows have EquipmentID values
-- that do not match the above records. You can add the FK later.
ALTER TABLE ISSUES
ADD CONSTRAINT FK_ISSUES_EQUIPMENT
    FOREIGN KEY (EQUIPMENT_ID)
    REFERENCES PLANT_EQUIPMENT(EQUIPMENT_ID);
