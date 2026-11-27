CREATE TABLE [dbo].[Contratacion] (
    [IDContratacion]    INT IDENTITY(1,1)  NOT NULL,
    [IDSolicitud] INT NOT NULL UNIQUE,
    [FechaContratacion] DATE         NOT NULL,
    [FechaInicio]       DATE         NOT NULL,
    [FechaFin]          DATE         NOT NULL,
    [Importe]           DECIMAL(10,2)          NOT NULL,
    [Observacion]       VARCHAR (60) NULL,
    PRIMARY KEY CLUSTERED ([IDContratacion] ASC),
    FOREIGN KEY ([IDSolicitud]) REFERENCES [dbo].[Solicitud] ([IDSolicitud])
);

