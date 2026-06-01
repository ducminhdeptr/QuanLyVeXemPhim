USE QuanLyDatVePhim;
GO

DELETE FROM TaiKhoan;
GO

-- admin123: $2a$11$Gj8gHg974MfpBZGHH4FHDuf4mhxbNnM4EQAmHNvfHfw72ovdJQXya
-- user123: $2a$11$l8cBJXdPf0BhGKCDWNXmt.PrvypjEIqkSZdtZQQJetGC6r5zHOoze

INSERT INTO TaiKhoan (Username, PasswordHash, Role, CreatedAt) VALUES 
('admin', '$2a$11$Gj8gHg974MfpBZGHH4FHDuf4mhxbNnM4EQAmHNvfHfw72ovdJQXya', 'Admin', GETDATE()),
('user', '$2a$11$l8cBJXdPf0BhGKCDWNXmt.PrvypjEIqkSZdtZQQJetGC6r5zHOoze', 'User', GETDATE());
GO

SELECT Id, Username, LEN(PasswordHash) as PasswordHashLength, Role FROM TaiKhoan;
GO
