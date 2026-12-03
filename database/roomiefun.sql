-- RoomieApp database (PostgreSQL)
-- Run this whole file to create a fresh database with test data.
-- It can be re-run: the drop statements remove the old tables first.

drop table if exists users;
drop table if exists schedule;
drop table if exists chore;
drop table if exists tenant;
drop table if exists household;
-- The sequences are dropped after the tables, because the tables use them as default values
drop sequence if exists schedule_id_seq;
drop sequence if exists tenant_id_seq;
drop sequence if exists chore_id_seq;

-- A household is one shared home. Roommates and chores always belong to one household.
create table household
    (household_ID  varchar(15),
     name          varchar(50) not null,
     address       varchar(100),
     primary key (household_ID)
    );

create table tenant
    (tenant_ID     varchar(15),
     household_ID  varchar(15) not null,
     name          varchar(50),
     email         varchar(50),
     moveInDate    date,
     primary key (tenant_ID),
     -- A household cannot be deleted while roommates still live in it (default: no action)
     foreign key (household_ID) references household (household_ID)
    );

create table chore
    (chore_ID      varchar(20),
     description   varchar(150),
     room_name     varchar(150),
     frequency     varchar(20) check (frequency in ('Daily', 'Weekly', 'Monthly', 'Yearly')),
     -- How heavy the chore is. Used by "Generate next month" to share the work fairly.
     -- Same range as the Angular form (1-5).
     points        integer not null default 1 check (points between 1 and 5),
     household_ID  varchar(15) not null,
     primary key (chore_ID),
     foreign key (household_ID) references household (household_ID)
    );

create table schedule
    (schedule_ID   varchar(15),
     tenant_ID     varchar(15),
     chore_ID      varchar(20),
     dueDate       date,
     status        varchar(20) check (status in ('Pending', 'Completed', 'Overdue')),
     primary key (schedule_ID),
     -- If a tenant or chore is deleted, its schedule rows are kept but the reference becomes NULL
     foreign key (tenant_ID) references tenant (tenant_ID)
         on delete set null,
     foreign key (chore_ID) references chore (chore_ID)
         on delete set null
    );

-- Households
insert into household (household_ID, name, address) values
('H001', 'Nørrebro Apartment', 'Nørrebrogade 12, 2200 København N'),
('H002', 'Vesterbro House',    'Istedgade 45, 1650 København V');

-- Tenants
insert into tenant (tenant_ID, household_ID, name, email, moveInDate) values
('T001', 'H001', 'Alice Johnson',  'alice.johnson@email.com',  '2023-01-15'),
('T002', 'H001', 'Brian Smith',    'brian.smith@email.com',    '2023-03-01'),
('T003', 'H001', 'Carla Diaz',     'carla.diaz@email.com',     '2023-06-20'),
('T004', 'H002', 'David Kim',      'david.kim@email.com',      '2024-01-10'),
('T005', 'H002', 'Emma Wilson',    'emma.wilson@email.com',    '2024-05-05');

-- Chores
insert into chore (chore_ID, description, room_name, frequency, points, household_ID) values
('C001', 'Wash dishes',            'Kitchen',      'Daily',   2, 'H001'),
('C002', 'Take out trash',         'Kitchen',      'Weekly',  1, 'H001'),
('C003', 'Vacuum living room',     'Living Room',  'Weekly',  2, 'H001'),
('C004', 'Clean bathroom',         'Bathroom',     'Weekly',  4, 'H001'),
('C005', 'Mop floors',             'Hallway',      'Monthly', 3, 'H001'),
('C006', 'Deep clean fridge',      'Kitchen',      'Yearly',  5, 'H001'),
('C007', 'Wash dishes',            'Kitchen',      'Daily',   2, 'H002'),
('C008', 'Take out trash',         'Kitchen',      'Weekly',  1, 'H002'),
('C009', 'Clean bathroom',         'Bathroom',     'Weekly',  4, 'H002'),
('C010', 'Water the plants',       'Living Room',  'Weekly',  1, 'H002');

-- Schedule
-- November 2026 is in the past (Completed or Overdue), December 2026 is upcoming (Pending).
-- The roommates are deliberately different, so the overview shows several scenarios:
--   Alice: reliable and ahead      Brian: falls behind (most overdue)
--   Carla: average                 David: just started, everything on time so far
--   Emma:  mostly on time, a few overdue
insert into schedule (schedule_ID, tenant_ID, chore_ID, dueDate, status) values
-- Alice (H001)
('S001', 'T001', 'C001', '2026-11-02', 'Completed'),
('S002', 'T001', 'C002', '2026-11-05', 'Completed'),
('S003', 'T001', 'C003', '2026-11-09', 'Completed'),
('S004', 'T001', 'C001', '2026-11-14', 'Completed'),
('S005', 'T001', 'C004', '2026-11-18', 'Completed'),
('S006', 'T001', 'C002', '2026-11-24', 'Completed'),
('S007', 'T001', 'C003', '2026-12-03', 'Pending'),
('S008', 'T001', 'C006', '2026-12-15', 'Pending'),
-- Brian (H001)
('S009', 'T002', 'C003', '2026-11-03', 'Overdue'),
('S010', 'T002', 'C004', '2026-11-06', 'Completed'),
('S011', 'T002', 'C001', '2026-11-10', 'Overdue'),
('S012', 'T002', 'C002', '2026-11-17', 'Overdue'),
('S013', 'T002', 'C005', '2026-11-21', 'Completed'),
('S014', 'T002', 'C004', '2026-11-26', 'Overdue'),
('S015', 'T002', 'C001', '2026-12-02', 'Pending'),
('S016', 'T002', 'C003', '2026-12-08', 'Pending'),
-- Carla (H001)
('S017', 'T003', 'C001', '2026-11-04', 'Completed'),
('S018', 'T003', 'C005', '2026-11-08', 'Completed'),
('S019', 'T003', 'C002', '2026-11-12', 'Completed'),
('S020', 'T003', 'C004', '2026-11-19', 'Overdue'),
('S021', 'T003', 'C003', '2026-11-25', 'Completed'),
('S022', 'T003', 'C001', '2026-12-01', 'Pending'),
('S023', 'T003', 'C002', '2026-12-10', 'Pending'),
('S024', 'T003', 'C004', '2026-12-17', 'Pending'),
-- David (H002)
('S025', 'T004', 'C008', '2026-11-23', 'Completed'),
('S026', 'T004', 'C007', '2026-12-01', 'Pending'),
('S027', 'T004', 'C009', '2026-12-04', 'Pending'),
('S028', 'T004', 'C010', '2026-12-09', 'Pending'),
('S029', 'T004', 'C008', '2026-12-14', 'Pending'),
('S030', 'T004', 'C007', '2026-12-18', 'Pending'),
-- Emma (H002)
('S031', 'T005', 'C007', '2026-11-02', 'Completed'),
('S032', 'T005', 'C010', '2026-11-06', 'Completed'),
('S033', 'T005', 'C009', '2026-11-11', 'Overdue'),
('S034', 'T005', 'C008', '2026-11-13', 'Completed'),
('S035', 'T005', 'C007', '2026-11-20', 'Completed'),
('S036', 'T005', 'C010', '2026-11-24', 'Overdue'),
('S037', 'T005', 'C009', '2026-11-27', 'Completed'),
('S038', 'T005', 'C008', '2026-12-05', 'Pending');

-- From here on the database creates the ids itself, so the Angular app does not have to.
-- (If two people had the page open, they could both pick the same "next" id and the insert would fail.)
-- This must come after the test data above: each sequence continues from the highest seeded number.
-- lpad gives the same format as the test data: T006, C011, S039 (not T6).
create sequence tenant_id_seq;
select setval('tenant_id_seq', (select max(substring(tenant_ID from 2)::int) from tenant));
alter table tenant alter column tenant_ID set default ('T' || lpad(nextval('tenant_id_seq')::text, 3, '0'));

create sequence chore_id_seq;
select setval('chore_id_seq', (select max(substring(chore_ID from 2)::int) from chore));
alter table chore alter column chore_ID set default ('C' || lpad(nextval('chore_id_seq')::text, 3, '0'));

create sequence schedule_id_seq;
select setval('schedule_id_seq', (select max(substring(schedule_ID from 2)::int) from schedule));
alter table schedule alter column schedule_ID set default ('S' || lpad(nextval('schedule_id_seq')::text, 3, '0'));

-- Users for login (Lecture 10, slide 10)
-- pgcrypto gives us crypt() and gen_salt(), so passwords are stored hashed, never in plain text
create extension if not exists pgcrypto;

create table users (
    id SERIAL PRIMARY KEY,
    username TEXT UNIQUE NOT NULL,
    passwordhash TEXT NOT NULL,
    role TEXT NOT NULL
);

insert into users (username, passwordhash, role) values
('admin', crypt('admin123', gen_salt('bf')), 'admin');
