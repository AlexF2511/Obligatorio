CREATE TABLE [dbo].[TipoCliente] (
    [IDTipoCliente] INT IDENTITY(1,1)  NOT NULL,
    [Nombre]        VARCHAR (30) NOT NULL,
    [Descripcion]   VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([IDTipoCliente] ASC)
);

