-- RoomieApp database (PostgreSQL)
-- Run this whole file to create a fresh database with test data.
-- It can be re-run: the drop statements remove the old tables first.

drop table if exists users;
drop table if exists schedule;
drop table if exists chore;
drop table if exists tenant;

create table tenant
    (tenant_ID     varchar(15),
     name          varchar(50),
     email         varchar(50),
     moveInDate    date,
     primary key (tenant_ID)
    );

create table chore
    (chore_ID      varchar(20),
     description   varchar(150),
     room_name     varchar(150),
     frequency     varchar(20) check (frequency in ('Daily', 'Weekly', 'Monthly', 'Yearly')),
     -- How heavy the chore is. Used by "Generate next month" to share the work fairly.
     -- Same range as the Angular form (1-10).
     points        integer not null default 1 check (points between 1 and 10),
     primary key (chore_ID)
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

-- Tenants
insert into tenant (tenant_ID, name, email, moveInDate) values
('T001', 'Alice Johnson',  'alice.johnson@email.com',  '2023-01-15'),
('T002', 'Brian Smith',    'brian.smith@email.com',    '2023-03-01'),
('T003', 'Carla Diaz',     'carla.diaz@email.com',     '2023-06-20'),
('T004', 'David Kim',      'david.kim@email.com',      '2024-01-10'),
('T005', 'Emma Wilson',    'emma.wilson@email.com',    '2024-05-05');

-- Chores
insert into chore (chore_ID, description, room_name, frequency, points) values
('C001', 'Wash dishes',            'Kitchen',      'Daily',   2),
('C002', 'Take out trash',         'Kitchen',      'Weekly',  1),
('C003', 'Vacuum living room',     'Living Room',  'Weekly',  2),
('C004', 'Clean bathroom',         'Bathroom',     'Weekly',  4),
('C005', 'Mop floors',             'Hallway',      'Monthly', 3),
('C006', 'Deep clean fridge',      'Kitchen',      'Yearly',  5);

-- Schedule
insert into schedule (schedule_ID, tenant_ID, chore_ID, dueDate, status) values
('S001', 'T001', 'C001', '2025-09-10', 'Completed'),
('S002', 'T001', 'C002', '2025-09-14', 'Pending'),
('S003', 'T002', 'C003', '2025-09-12', 'Overdue'),
('S004', 'T002', 'C004', '2025-09-15', 'Pending'),
('S005', 'T003', 'C001', '2025-09-11', 'Completed'),
('S006', 'T003', 'C005', '2025-09-20', 'Pending'),
('S007', 'T004', 'C002', '2025-09-13', 'Overdue'),
('S008', 'T004', 'C006', '2025-12-01', 'Pending'),
('S009', 'T005', 'C003', '2025-09-16', 'Pending'),
('S010', 'T005', 'C004', '2025-09-09', 'Completed');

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
