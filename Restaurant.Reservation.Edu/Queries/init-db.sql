create table if not exists reservations
(
    id       integer generated always as identity,
    at       timestamp   not null,
    name     varchar(50) not null,
    email    varchar(50) not null,
    quantity integer     not null,
    primary key (id)
);