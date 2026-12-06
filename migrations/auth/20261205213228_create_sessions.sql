-- ==========================================================================
-- +goose Up
-- ==========================================================================

create table Sessions (
  SessionId integer primary key autoincrement,
  DeviceToken text,
  UserId integer,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp,
  foreign key (UserId) references Users(UserId) on delete cascade
) strict;


-- ==========================================================================
-- +goose Down
-- ==========================================================================

drop table Sessions;
