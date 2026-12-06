-- ==========================================================================
-- +goose Up
-- ==========================================================================

create table Users (
  UserId integer primary key autoincrement,
  Email text,
  OtpSecret text,
  OtpEnabled integer not null default 0,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;


-- ==========================================================================
-- +goose Down
-- ==========================================================================

drop table Users;
