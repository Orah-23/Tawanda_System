USE [D:\CMPG 223 FINAL PROJECT\GUI\TAWANDA SYSTEM\DBTAWANDA.MDF]
GO

/****** Object:  Table [TawandaSchema].[Children]    Script Date: 2024/09/01 16:16:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [TawandaSchema].[Children](
	[Child_ID] [int] IDENTITY(1,1) NOT NULL,
	[Child_LName] [varchar](30) NULL,
	[Child_FName] [varchar](30) NULL,
	[ID_Number] [char](13) NULL,
	[Arrival_Date] [date] NULL,
	[Accepted_YN] [bit] NULL,
	[Departure_Date] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[Child_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [TawandaSchema].[Donation_Details]    Script Date: 2024/09/01 16:16:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [TawandaSchema].[Donation_Details](
	[Donation_ID] [int] NOT NULL,
	[DonationT_ID] [int] NOT NULL,
	[DonationD_Amount] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[DonationT_ID] ASC,
	[Donation_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [TawandaSchema].[Donation_Types]    Script Date: 2024/09/01 16:16:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [TawandaSchema].[Donation_Types](
	[DonationT_ID] [int] IDENTITY(1,1) NOT NULL,
	[Description] [varchar](30) NULL,
PRIMARY KEY CLUSTERED 
(
	[DonationT_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [TawandaSchema].[Donations]    Script Date: 2024/09/01 16:16:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [TawandaSchema].[Donations](
	[Donation_ID] [int] IDENTITY(1,1) NOT NULL,
	[Sponsor_ID] [int] NULL,
	[Donation_Date] [date] NULL,
	[Donation_Amount] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Donation_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [TawandaSchema].[Sponsors]    Script Date: 2024/09/01 16:16:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [TawandaSchema].[Sponsors](
	[Sponsor_ID] [int] IDENTITY(1,1) NOT NULL,
	[Sponsor_LName] [varchar](30) NULL,
	[Sponsor_FName] [varchar](30) NULL,
	[Sponsor_EmailAddr] [varchar](50) NULL,
	[Sponsor_PhoneNo] [char](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[Sponsor_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [TawandaSchema].[Donation_Details]  WITH CHECK ADD  CONSTRAINT [FK_Donation_Types_Donation_Details] FOREIGN KEY([DonationT_ID])
REFERENCES [TawandaSchema].[Donation_Types] ([DonationT_ID])
GO

ALTER TABLE [TawandaSchema].[Donation_Details] CHECK CONSTRAINT [FK_Donation_Types_Donation_Details]
GO

ALTER TABLE [TawandaSchema].[Donation_Details]  WITH CHECK ADD  CONSTRAINT [FK_Donations_Donation_Details] FOREIGN KEY([Donation_ID])
REFERENCES [TawandaSchema].[Donations] ([Donation_ID])
GO

ALTER TABLE [TawandaSchema].[Donation_Details] CHECK CONSTRAINT [FK_Donations_Donation_Details]
GO

ALTER TABLE [TawandaSchema].[Donations]  WITH CHECK ADD  CONSTRAINT [FK_Donations_ToSponsors] FOREIGN KEY([Sponsor_ID])
REFERENCES [TawandaSchema].[Sponsors] ([Sponsor_ID])
GO

ALTER TABLE [TawandaSchema].[Donations] CHECK CONSTRAINT [FK_Donations_ToSponsors]
GO


