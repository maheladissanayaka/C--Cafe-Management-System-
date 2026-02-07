CREATE TABLE users
(
	id int primary key identity (1,1),
	username varchar(MAX) NULL,
	password varchar(MAX) NULL,
	profile_image Varchar(MAX) NULL,
	role varchar(MAX) NULL,
	status varchar(MAX) NULL,
	data_reg date NULL

)

select * from users 


INSERT INTO users (username, password, profile_image, role, status, data_reg) values('admin', 'admin123', '', 'Admin', 'Active', '2023-11-01');


