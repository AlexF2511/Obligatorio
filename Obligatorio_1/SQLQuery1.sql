insert into TipoCliente (Nombre, Descripcion) values
('Particular', 'Persona fisica'),
('Empresa', 'Empresa');

insert into TipoEvento (Nombre, Descripcion) values
('Boda', 'Celebracion matrimonial'),
('Fiesta', 'Celebracion personal'),
('Corporativo', 'Celebracion de empresa');

insert into TipoEquipamiento (Nombre, Descripcion, EsIndividual) values
('Consola de sonido', 'Consola profesional', 1),
('Parlante', 'Potencia 600w', 0),
('Cables parlante', 'Cables 10m', 0);

insert into Deposito (Nombre, Direccion, Descripcion) values
('Deposito principal', 'Av. Principal 1234', 'Deposito principal');

insert into Cliente (Nombre, Documento, Telefono, Email, Direccion, IDTipoCliente) values
('Alex Fripp', '55555555', '099123456', 'alexfripp@gmail.com', 'Avenida 1234', 1);

insert into Eventos (Fecha, Ubicacion, HoraInicio, HoraFin, CantAsist, IDCliente, IDTipoEvento) values
('2026-12-24', 'Mi casa', '2026-12-24 20:00:00', '2026-12-25 04:00:00', 20, 1, 2);