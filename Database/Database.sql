create table Kategorija
(
	Id int identity,
	Naziv nvarchar(100) not null,
	constraint PK_Kategorija primary key(Id)
)

go
create table Hrana
(
	Id int identity,
	Naziv nvarchar(100) not null,
	Opis nvarchar(1000) not null,
	Cijena money not null constraint CH_cijena check(Cijena > 0),
	KategorijaId int not null,
	SlikaUrl nvarchar(500) null,
	constraint PK_Hrana primary key(Id),
	constraint FK_KategorijaId foreign key (KategorijaId) references Kategorija(Id)
)
go
create table Alergen
(
	Id int identity,
	Naziv nvarchar(100) not null,
	constraint PK_Alergen primary key(Id)
)
go
create table HranaAlergen
(
	HranaId int not null,
	AlergenId int not null,
	constraint PK_HranaAlergen primary key(HranaId,AlergenId),
	constraint FK_HranaId_HranaAlergen foreign key (HranaId) references Hrana(Id) on delete cascade,
	constraint FK_AlergenId foreign key (AlergenId) references Alergen(Id) on delete cascade
)
go
create table UserRole
(
	Id int identity,
	Naziv nvarchar(100)not null,
	constraint PK_UserRole primary key(Id)
)
go
create table Korisnik
(
	Id int identity,
	KorisnickoIme nvarchar(50) not null,
	LozinkaHash nvarchar(256) not null,
	LozinkaSalt nvarchar(256) not null,
	Ime nvarchar(256) not null,
	Prezime nvarchar(256) not null,
	Email nvarchar(256) not null,
	Telefon nvarchar(256) null,
	UserRoleId int not null default (1),
	constraint PK_Korisnik primary key(Id),
	constraint FK_UserRole foreign key(UserRoleId) references UserRole(Id)
)
go
create table [Log]
(
	Id int identity,
	[Timestamp] datetime not null default getdate(),
	[Level] nvarchar(50)not null,
	[Message] nvarchar(2000)not null,
	constraint PK_Log primary key(Id)
)
go
create table Narudzba
(
	Id int identity,
	KorisnikId int not null,
	Datum datetime not null default getdate(),
	constraint PK_Narudzba primary key(Id),
	constraint FK_KorisnikId foreign key(KorisnikId) references Korisnik(Id) on delete cascade
)
go
create table NarudzbaStavka
(
	NarudzbaId int not null,
	HranaId int not null,
	Kolicina int not null check (Kolicina > 0),
	constraint PK_NarudzbaStavka primary key(NarudzbaId,HranaId),
	constraint FK_HranaId_NarudzbaStavka foreign key (HranaId) references Hrana(Id) on delete cascade,
	constraint FK_NarudzbaId foreign key (NarudzbaId) references Narudzba(Id) on delete cascade	
)
go

insert into Kategorija(Naziv)values(N'Pizza'),(N'Grill'),(N'Burger'),(N'Prilog'),(N'Salata'),(N'Umak')

go
insert into Alergen (Naziv) VALUES
(N'Gluten'),               -- tijesto, lepinje, peciva
(N'Jaja'),                 -- umaci, pohanje, peciva
(N'Mlijecni proizvodi'),  -- sir, vrhnje, maslac
(N'Soja'),                -- industrijski umaci, burgeri
(N'Gorusica'),            -- senf, marinade
(N'Sezam')             -- burger peciva


go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Margarita',N'Pizza s rajcicom i sirom',6.5,1),
(N'Capricciosa',N'Pizza s gljivama, sunkom i sirom',7.5,1),
(N'Vegetariana',N'Pizza s povrcem i mozzarellom',8,1),
(N'Funghi',N'Pizza s gljivama i sirom',6.8,1),
(N'Quattro Formaggi',N'Pizza s cetiri vrte sira',7.8,1),
(N'Slavonska',N'Ljuta pizza s kulenom i feferonima',7.9,1),
(N'Prosciutto',N'Pizza s mozzarelom, prsutom i rikulom',9.5,1),
(N'Tuna',N'Pizza s tunom',8.5,1),
(N'Vesuvio',N'Pizza s rajcicom, sunkom i sirom',7,1),
(N'Bianco',N'Pizza s vrhnjem, rikulom i cesnjakom',8.5,1)

go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Cevapi',N'Juneci cevapi u lepinji s lukom',6.7,2),
(N'Pileci raznjici',N'Marinirani pileci raznjici',9,2),
(N'Cevapi u lepinji',N'Juneci cevapi s lukom i ajvarom',7.9,2),
(N'Svinjski vrat',N'Vrat s rostilja, prilog po izboru',10.2,2),
(N'Pileci file',N'File piletine s rostilja',9.7,2),
(N'Pljeskavica',N'Juneca pljeskavica',6.7,2),
(N'Leskovacka pljeskavica',N'Ljuta juneca pljeskavica',8.5,2),
(N'Pljeskavica punjena sirom',N'Juneca pljeskavica punjena s sirom',8.7,2),
(N'Pileci raznjici',N'Pileci raznjici omotani pancetom',7.2,2),
(N'Kobasica rostiljka',N'Grill kobasica',7,2)

go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Hamburger',N'Burger s junecim mesom',6,3),
(N'Cheeseburger',N'Burger s junecim mesom i sirom',6.4,3),
(N'Bacon Burger',N'Burger s slaninom i sirom',6.6,3),
(N'Chicken Burger',N'Burger s pohanom piletinom',6.7,3),
(N'BBQ Burger',N'Burger s BBQ umakom i lukom',6.4,3),
(N'Veggie Burger',N'Burger s povrtnom pljeskavicom',6,3),
(N'Double Burger',N'Burger s dvije pljeskavice',6,3),
(N'Spicy Burger',N'Ljuti burger s jalapeno papricicama',6,3),
(N'Guacamole Burger',N'Burger s guacamole umakom',6,3),
(N'Double Hamburger',N'Burger s dvije junece pljeskavice',6,3)

go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Lepinja',N'Domaca lepinja s cesnjakom',1.4,4),
(N'Pomfrit','',2.7,4),
(N'Pomfrit od batata','',3.7,4),
(N'Povrce sa zara','',3.7,4),
(N'Njoki na maslacu','',3.2,4),
(N'Pire krumpir','',3.2,4),
(N'Krumpir ispod peke','',3.2,4),
(N'Zapeceni grah','',4.7,4),
(N'Kroketi','',3.2,4),
(N'Sampinjoni sa zara','',3.8,4)

go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Pecena paprika',N'Paprika pecena na grill-u',3.3,5),
(N'Rajcica salata',N'Salata s domacim rajcicama',2.7,5),
(N'Zelena salata','',2.7,5),
(N'Kupus salata',N'Paprika pecena na grill-u',3.3,5),
(N'sopska salata','',4.4,5),
(N'Sezonska salata','',3.3,5),
(N'Rikola salata','',3.3,5),
(N'Svjezi krastavci','',2.7,5),
(N'Krastavci s vrhnjem i cesnjakom','',4.1,5),
(N'Salata rikula, cherry rajcica i grana padano','',4.2,5)

go

insert into Hrana(Naziv,Opis,Cijena,KategorijaId)values
(N'Ketchup','',1.4,6),
(N'Majoneza','',1.4,6),
(N'Tartar','',1.4,6),
(N'Ajvar','',1.8,6),
(N'Kajmak','',2.4,6),
(N'Urnebes namaz','',2.7,6),
(N'BBQ umak','',2,6),
(N'Umak od sampinjona','',2.4,6),
(N'Umak od prsuta i kadulje','',3.4,6),
(N'Umak od tartufate','',3.5,6)

go

INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (1, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (1, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (2, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (2, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (3, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (3, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (4, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (4, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (5, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (5, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (6, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (6, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (7, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (7, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (8, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (8, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (9, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (9, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (10, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (10, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (11, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (11, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (11, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (12, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (12, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (12, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (13, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (13, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (13, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (14, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (14, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (14, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (15, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (15, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (15, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (16, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (16, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (16, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (17, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (17, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (17, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (18, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (18, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (18, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (19, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (19, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (19, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (20, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (20, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (20, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (21, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (21, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (21, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (21, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (22, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (22, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (22, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (22, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (23, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (23, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (23, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (23, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (24, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (24, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (24, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (24, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (25, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (25, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (25, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (25, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (26, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (26, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (26, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (26, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (27, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (27, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (27, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (27, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (28, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (28, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (28, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (28, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (29, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (29, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (29, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (29, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (30, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (30, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (30, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (30, 6);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (31, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (31, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (32, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (32, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (33, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (33, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (34, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (34, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (35, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (35, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (36, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (36, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (37, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (37, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (38, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (38, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (39, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (39, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (40, 1);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (40, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (49, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (51, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (51, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (51, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (52, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (52, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (52, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (53, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (53, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (53, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (54, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (54, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (54, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (55, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (55, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (55, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (56, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (56, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (56, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (57, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (57, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (57, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (58, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (58, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (58, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (59, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (59, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (59, 5);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (60, 2);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (60, 3);
INSERT INTO HranaAlergen (HranaId, AlergenId) VALUES (60, 5);

go
insert into UserRole(Naziv)values('Korisnik'),('Admin')
go

insert into Korisnik(KorisnickoIme,LozinkaHash,LozinkaSalt,Ime,Prezime,Email,UserRoleId)
values('admin','AN0104YV5Mn/OQ89UmPbF2t2tJStKe3KFLqQC9mWqZQ=', 'Ms/0Ilchggpcag7k3X+kDw==','admin','admin','admin@example.com',2), --admin
('kiki','rJaR26OQAAExzAuiygUH6KU/PAsIeeiRRVETnmxBw+k=','MCGo/ASDtWiAtUIUx1X8Kw==','Kristijan',N'Gaspar','kiki@example.com',1), --kiki
('ana','DPXhktJvR8TBP0SFqNMG8BjpFzB5v+Hzfb665SHHdiI=','aZ8uPtBT6pkInPoxgUBSpg==','Ana','Anic','ana@example.com',1), --ana1
('pero','hA4JAZfYrVW2V4z8N3JIMVFj/igtrxTh5wkYl2VPvMA=','ht11GwJ5dOVlD5rYvkZJ2A==','Pero','Peric','pero@example.com',1), --pero
('ivo','9lMA1IhfkbeVZQLguj7R1iGCGx5RNFcWXya8Wp+o780=','g+5XBO9+bSGFPJm+jgacKw==','Ivo','Ivic','ivo@example.com',1), --ivo1
('marko','mqtI54fs6ki3Li3hYCFPlsvFvV2xp7KNNCsKITJ9Nro=','8LiuU+v8CnLsjh20hOAjyw==','Marko','Markic','marko@example.com',1) --marko

go
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=1 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=2 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=3 je azurirana.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=4 je obrisana.')
insert into [Log] ([Level], [Message]) values ('Warning', N'Hrana s Id=55 nije pronadena.')
insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom spremanja hrane s Id=6.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=7 je azurirana.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=8 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Warning', N'Hrana s ID-om {id} nije pronadena."')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=10 je stvorena.')

insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom spremanja hrane s Id=¸33.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=10 je azurirana.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=25 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom kreiranja hrane.')
insert into [Log] ([Level], [Message]) values ('Warning', N'Hrana s Id=77 nije pronadena.')
insert into [Log] ([Level], [Message]) VALUES ('Info', N'Hrana s Id=16 je obrisana.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=33 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Warning', N'Hrana s Id=12 nije pronadena.')
insert into [Log] ([Level], [Message]) values ('Warning', N'Neuspjesno azuriranje Hrane - nevazeci podaci.')
insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom brisanja hrane s Id=¸33.')

insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom pretrazivanja Hrane')
insert into [Log] ([Level], [Message]) values ('Info', N'Dohvacena Hrana s nazivom Pizza."')
insert into [Log] ([Level], [Message]) values ('Warning', N'Hrana s Id=98 nije pronadena.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=51 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Info', N'Dohvacena Hrana za Kategoriju s ID-om 1.')
insert into [Log] ([Level], [Message]) values ('Info', N'Dohvaceni Alergeni za Hranu s ID-om 4.')
insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom dohvacanja Alergena za Hranu s ID-om 50.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=34 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Info', N'Hrana s Id=44 je stvorena.')
insert into [Log] ([Level], [Message]) values ('Error', N'Greska prilikom kreiranja hrane.')
go

insert  into Narudzba(KorisnikId)values(2),(3),(4),(5),(6)

go

insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(1,1,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(1,11,3)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(1,47,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(1,53,3)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(2,16,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(2,32,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(2,55,1)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(2,56,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(2,46,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(3,27,1)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(3,33,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(3,51,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(4,3,3)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(4,8,1)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,26,1)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,28,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,32,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,31,1)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,47,2)
insert into NarudzbaStavka(NarudzbaId,HranaId,Kolicina)values(5,56,3)