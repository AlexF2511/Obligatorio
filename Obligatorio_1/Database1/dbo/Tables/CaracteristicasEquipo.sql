CREATE TABLE [dbo].[CaracteristicasEquipo] (
    [IDCaracteristicasEquipo] INT IDENTITY(1,1)  NOT NULL,
    [Nombre]                  VARCHAR (50) NOT NULL,
    [Descripcion]             VARCHAR (60) NOT NULL,
    [IDEquipo]                INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDCaracteristicasEquipo] ASC),
    FOREIGN KEY ([IDEquipo]) REFERENCES [dbo].[Equipo] ([IDEquipo]),
    UNIQUE NONCLUSTERED ([Nombre] ASC)
);

