CREATE TABLE [dbo].[Pagos] (
    [IDPago]            INT IDENTITY(1,1) NOT NULL,
    [Fecha]              DATE         NOT NULL,
    [Importe]            DECIMAL(10,2)          NOT NULL,
    [Metodo]             VARCHAR (20) NOT NULL,
    [Observacion]    VARCHAR (60) NULL,
    [IDContratacion] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDPago] ASC),
    FOREIGN KEY ([IDContratacion]) REFERENCES [dbo].[Contratacion] ([IDContratacion])
);

