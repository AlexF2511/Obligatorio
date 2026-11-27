CREATE TABLE [dbo].[Devolucion] (
    [IDDevolucion]          INT IDENTITY(1,1) NOT NULL,
    [IDContratacion] INT NOT NULL UNIQUE,
    [Fecha]                 DATE         NOT NULL,
    [Estado]                VARCHAR (20) NOT NULL,
    [Observacion]           VARCHAR (60) NOT NULL,
    [Danios]                VARCHAR (60) NULL,
    [Faltantes]             VARCHAR (60) NULL,
    [RequiereMantenimiento] BIT          DEFAULT ((0)) NOT NULL,
    [CargosAdicionales]     DECIMAL(10,2)          NULL,
    [Ubicacion]             VARCHAR (60) NOT NULL,
    PRIMARY KEY CLUSTERED ([IDDevolucion] ASC),
    FOREIGN KEY ([IDContratacion]) REFERENCES [dbo].[Contratacion] ([IDContratacion])
);

