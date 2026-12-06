-- ==========================================================================
-- +goose Up
-- ==========================================================================

insert into
  Todos (Title, Details)
values
  ('Buy groceries', 'Pick up milk, bread, eggs, fresh vegetables and coffee.'),
  ('Pay electricity bill', 'Check the latest electricity statement and pay the outstanding balance.'),
  ('Clean the kitchen', 'Wipe down worktops, clean the hob and mop the floor.'),
  ('Book dentist appointment', 'Arrange a routine dental check-up for next month.'),
  ('Fix garden gate', 'Tighten the hinges and replace the broken latch.'),
  ('Renew car insurance', 'Compare renewal quotes and arrange a new policy before the current one expires.'),
  ('Organise desk', 'Sort through paperwork, tidy cables and clear unnecessary items.'),
  ('Water the plants', 'Water the indoor plants and check whether the garden needs watering.'),
  ('Back up laptop', 'Run a full backup of important documents, photos and project files.'),
  ('Read a book', 'Spend at least thirty minutes reading before going to bed.'),
  ('Arrange weekend trip', 'Research somewhere interesting to visit and book accommodation if necessary.'),
  ('Update personal website', 'Review the homepage, update the portfolio and check all links are working.');


-- ==========================================================================
-- +goose Down
-- ==========================================================================

delete from Todos;
