USE [Decanat_DB]
GO

/****** Object:  Table [dbo].[Должность]    Script Date: 30.03.2026 21:07:06 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Должность](
	[ID] [int] IDENTITY(0,1) NOT NULL,
	[Название] [nvarchar](40) NOT NULL,
	[Заработная_плата] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Должность] ADD  DEFAULT ((0)) FOR [Заработная_плата]
GO

ALTER TABLE [dbo].[Должность]  WITH CHECK ADD CHECK  (([Заработная_плата]>=(0)))
GO


