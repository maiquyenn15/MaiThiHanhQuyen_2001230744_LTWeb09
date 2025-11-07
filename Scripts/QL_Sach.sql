Create database QL_Sach
Use QL_Sach
Go

Create table ChuDe
(
	MaChuDe int primary key,
	TenChuDe nvarchar(100)
)

Create table NhaXuatBan
(
	MaNXB int primary key,
	TenNXB nvarchar(100),
	DiaChi nvarchar(100),
	DienThoai char(10),
)

Create table Sach
(
	MaSach int primary key,
	TenSach nvarchar(100),
	GiaBan money,
	MoTa nvarchar(100),
	NgayCapNhat datetime,
	AnhBia nvarchar(100),
	SoLuongTon int,
	MaChuDe int,
	MaNXB int,
	Moi nvarchar(100),
	foreign key (MaChuDe) references ChuDe (MaChuDe),
	foreign key (MaNXB) references NhaXuatBan (MaNXB)
)

Create table TacGia
(
	MaTacGia int primary key,
	TenTacGia nvarchar(100),
	DiaChi nvarchar(100),
	TieuSu nvarchar(100),
	DienThoai char(10)
)

Create table ThamGia
(
	MaSach int,
	MaTacGia int,
	VaiTro nvarchar(100),
	ViTri nvarchar(100),
	primary key (MaSach, MaTacGia),
	foreign key (MaSach) references Sach (MaSach),
	foreign key (MaTacGia) references TacGia (MaTacGia)
)

Create table KhachHang
(
	MaKH int primary key,
	HoTen nvarchar(100),
	NgaySinh datetime,
	GioiTinh nvarchar(10),
	DienThoai char(10),
	TaiKhoan nvarchar(100),
	MatKhau nvarchar(100),
	Email nvarchar(100),
	DiaChi nvarchar(100)
)

Create table DonHang
(
	MaDonHang int primary key,
	NgayGiao datetime,
	NgayDat datetime,
	DaThanhToan nvarchar(100),
	TinhTrangGiaoHang nvarchar(100),
	MaKH int,
	Foreign key (MaKH) references KhachHang (MaKH)
)

Create table ChiTietDonHang
(
	MaDonHang int,
	MaSach int,
	SoLuong int,
	DonGia decimal,
	primary key (MaDonHang, MaSach),
	foreign key (MaDonHang) references DonHang (MaDonHang),
	foreign key (MaSach) references Sach (MaSach)
)

INSERT INTO ChuDe (MaChuDe, TenChuDe) VALUES 
	(1, N'Tiểu thuyết'),
	(2, N'Văn học'),
	(3, N'Cuộc sống'),
	(4, N'Trinh thám')
INSERT INTO NhaXuatBan (MaNXB, TenNXB) VALUES 
	(1, N'NXB Kim Đồng'),
	(2, N'Nhà Xuất Bản Trẻ'),
	(3, N'NXB Giáo Dục'),
	(4, N'Chuyển Thể')
INSERT INTO Sach (MaSach, TenSach, GiaBan, MoTa, NgayCapNhat, AnhBia, SoLuongTon, MaChuDe, MaNXB, Moi) VALUES 
	(1, N'Kỷ Luật Bản Thân', 150000, N'Sách hay về tư duy', '2025-01-01', 'sach1.jpg', 10, 3, 1, N'New'),
	(2, N'Chị Sáu Ở Côn Đảo', 250000, N'Sách hay về anh hùng thời chiến', '2025-01-02', 'sach2.jpg', 5, 1, 2, N'Hot'),
	(3, N'SherLock Holmes', 300000, N'Suy luận viễn tưởng', '2025-01-03', 'sach3.jpg', 8, 4, 4, N'Best'),
	(4, N'Nhật Ký Trong Tù', 350000, N'Chủ Tịch Hồ Chí Minh', '2025-01-03', 'sach4.jpg', 12, 1, 3, N'Best'),
	(5, N'Khéo ăn nói sẽ có được thiên hạ', 250000, N'Thêm EQ cho cuộc sống', '2025-01-02', 'sach5.jpg', 7, 3, 1, N'Hot'),
	(6, N'Tắt đèn', 300000, N'Tác phẩm văn học', '2025-01-01', 'sach6.jpg', 10, 2, 3, N'New')
INSERT INTO TacGia (MaTacGia, TenTacGia, DiaChi, TieuSu, DienThoai) VALUES
	(1, N'Nguyễn Nhật Ánh', N'Quảng Nam', N'Tác giả nổi tiếng với truyện thiếu nhi', N'0901234567'),
	(2, N'Peg Dawson', N'Mỹ', N'Chuyên gia tâm lý học', N''),
	(3, N'Richard Guare', N'Mỹ', N'Chuyên gia giáo dục', N''),
	(4, N'Arthur Conan Doyle', N'Anh', N'Cha đẻ Sherlock Holmes', N''),
	(5, N'Hồ Chí Minh', N'Việt Nam', N'Chủ tịch nước', N''),
	(6, N'Nhiều tác giả', N'Việt Nam', N'Tập hợp các câu nói hay', N'')
INSERT INTO ThamGia (MaSach, MaTacGia, VaiTro, ViTri) VALUES
	(1, 1, N'Tác giả', N'Chính'),
	(2, 2, N'Tác giả', N'Chính'),
	(2, 3, N'Tác giả', N'Phụ'),
	(3, 4, N'Tác giả', N'Chính'),
	(4, 1, N'Tác giả', N'Chính'),
	(5, 5, N'Tác giả', N'Chính'),
	(6, 6, N'Tác giả', N'Chính')