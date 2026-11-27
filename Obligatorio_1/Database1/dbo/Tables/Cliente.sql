CREATE TABLE [dbo].[Cliente] (
    [IDCliente]     INT IDENTITY(1,1) NOT NULL,
    [Nombre]        VARCHAR (50) NOT NULL,
    [Documento]     VARCHAR (15) NOT NULL,
    [Telefono]      VARCHAR (20) NOT NULL,
    [Email]         VARCHAR (60) NOT NULL,
    [Direccion]     VARCHAR (100) NOT NULL,
    [IDTipoCliente] INT NOT NULL,
    [Activo]        BIT NOT NULL DEFAULT 1,
    PRIMARY KEY CLUSTERED ([IDCliente] ASC),
    FOREIGN KEY ([IDTipoCliente]) REFERENCES [dbo].[TipoCliente] ([IDTipoCliente]),
    UNIQUE NONCLUSTERED ([Documento] ASC)
);

