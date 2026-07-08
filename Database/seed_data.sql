-- Seed data for CRMConnect
-- Password for both users below is "Password123" (SHA-256 -> Base64, matching AuthService.cs's HashPassword method)

SET DEFINE OFF;
-- ^ Disables SQL*Plus's "&" substitution-variable parsing, since some values below contain "&" (e.g. "Fernando & Co").
--   Without this, SQL*Plus interactively prompts for a value instead of treating it as a literal character.

INSERT INTO users (name, email, password_hash, role) VALUES
  ('Admin User', 'admin@crmconnect.lk', 'AIxwOS46v70PpHu8LtlqqZvUnhWXJ/y6Dy5qvrOp1gE=', 'Admin');

INSERT INTO users (name, email, password_hash, role) VALUES
  ('Dinith Tharusha', 'tharusha@crmconnect.lk', 'AIxwOS46v70PpHu8LtlqqZvUnhWXJ/y6Dy5qvrOp1gE=', 'SalesRep');

INSERT INTO customers (name, email, phone, company, address, assigned_rep_id) VALUES
  ('Nimal Perera', 'nimal@pereratraders.lk', '0771234567', 'Perera Traders', 'Colombo 03', 2);

INSERT INTO customers (name, email, phone, company, address, assigned_rep_id) VALUES
  ('Saman Kumara', 'saman.k@kumaraholdings.com', '0719876543', 'Kumara Holdings', 'Kandy', 2);

INSERT INTO customers (name, email, phone, company, address, assigned_rep_id) VALUES
  ('Ishara Fernando', 'ishara.f@fernandoco.lk', '0765551212', 'Fernando & Co', 'Galle', 2);

COMMIT;
