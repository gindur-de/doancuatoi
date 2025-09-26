USE QuanLySinhVien;
ALTER TABLE dbo.SinhVien ALTER COLUMN NgaySinh date NULL;
ALTER TABLE dbo.SinhVien
ADD CONSTRAINT DF_SinhVien_NgaySinh
DEFAULT (CONVERT(date, DATEADD(year,-18,GETDATE()))) FOR NgaySinh;