USE [TabFoot]
GO

/****** Object:  Table [dbo].[Competicao]    Script Date: 24/12/2026 01:35:37 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Competicao]') AND type in (N'U'))
DROP TABLE [dbo].[Competicao]
GO

/****** Object:  Table [dbo].[Competicao]    Script Date: 24/12/2026 01:35:37 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Competicao](
	[Id] [uniqueidentifier] NOT NULL,
	[Descricao] [varchar](75) NOT NULL,
	[DataInicio] [date] NOT NULL,
	[DataTermino] [date] NOT NULL,
	[PontoVitoria] [tinyint] NOT NULL,
	[PontoEmpate] [tinyint] NOT NULL,
	[DataHoraInclusao] [datetimeoffset](7) NOT NULL,
	[DataHoraUltimaAlteracao] [datetimeoffset](7) NOT NULL,
 CONSTRAINT [PK_Competicao] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO