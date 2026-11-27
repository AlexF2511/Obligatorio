CREATE TABLE [dbo].[DetalleContratacion] (
    [IDDetalleContratacion] INT IDENTITY(1,1) NOT NULL,
    [IDContratacion]        INT NOT NULL,
    [Cantidad]              INT         NOT NULL,
    [PrecioUnitario]        DECIMAL(10,2)         NOT NULL,
    PRIMARY KEY CLUSTERED ([IDDetalleContratacion] ASC, [IDContratacion] ASC)
);

