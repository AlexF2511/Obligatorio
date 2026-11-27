CREATE TABLE [dbo].[Tarifa] (
    [IDTarifa]           INT IDENTITY(1,1)  NOT NULL,
    [Precio]             DECIMAL(10,2)          NOT NULL,
    [FechaDesde]         DATE         NULL,
    [FechaHasta]         DATE         NULL,
    [CantDias]           INT          NOT NULL,
    [Descripcion]        VARCHAR (50) NULL,
    [IDTipoCliente]      INT NOT NULL,
    [IDTipoEquipamiento] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDTarifa] ASC),
    FOREIGN KEY ([IDTipoCliente]) REFERENCES [dbo].[TipoCliente] ([IDTipoCliente]),
    FOREIGN KEY ([IDTipoEquipamiento]) REFERENCES [dbo].[TipoEquipamiento] ([IDTipoEquipamiento])
);

