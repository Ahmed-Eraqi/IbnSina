SELECT *
FROM dbo.Users

UPDATE dbo.Users SET Role = N'Admin' WHERE Email = N'ahmedmomen@gmail.com';
SELECT Id, FullName, Email, Role FROM dbo.Users;