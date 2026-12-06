-- ==========================================================================
-- +goose Up
-- ==========================================================================

create table Todos (
  TodoId integer primary key autoincrement,
  Title text not null,
  Details text not null,
  Completed integer not null default 0,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;


-- ==========================================================================
-- +goose Down
-- ==========================================================================

drop table Todos;
