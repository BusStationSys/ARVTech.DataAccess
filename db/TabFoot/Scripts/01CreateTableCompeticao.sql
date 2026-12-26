USE [TabFoot]
GO

ALTER TABLE [dbo].[Competicao] DROP CONSTRAINT [CK_Competicao_PontoEmpateMenorPontoVitoria]
GO

ALTER TABLE [dbo].[Competicao] DROP CONSTRAINT [CK_Competicao_DataInicioMenorIgualDataTermino]
GO

/****** Object:  Table [dbo].[Competicao]    Script Date: 25/12/2026 23:15:04 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Competicao]') AND type in (N'U'))
DROP TABLE [dbo].[Competicao]
GO

/****** Object:  Table [dbo].[Competicao]    Script Date: 25/12/2026 23:15:04 ******/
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

ALTER TABLE [dbo].[Competicao]  WITH CHECK ADD  CONSTRAINT [CK_Competicao_DataInicioMenorIgualDataTermino] CHECK  (([DataTermino]>=[DataInicio]))
GO

ALTER TABLE [dbo].[Competicao] CHECK CONSTRAINT [CK_Competicao_DataInicioMenorIgualDataTermino]
GO

ALTER TABLE [dbo].[Competicao]  WITH CHECK ADD  CONSTRAINT [CK_Competicao_PontoEmpateMenorPontoVitoria] CHECK  (([PontoVitoria]>[PontoEmpate]))
GO

ALTER TABLE [dbo].[Competicao] CHECK CONSTRAINT [CK_Competicao_PontoEmpateMenorPontoVitoria]
GO

