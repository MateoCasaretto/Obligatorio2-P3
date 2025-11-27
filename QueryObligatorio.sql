-- TABLA: EQUIPOS
INSERT INTO Equipos (Name) VALUES
('Desarrollo'),
('Marketing'),
('Ventas'),
('Soporte'),
('Administración'),
('Recursos Humanos'),
('Finanzas'),
('Infraestructura'),
('QA'),
('Dirección');

-- TABLA: GASTOS
INSERT INTO Gastos (Name, Description) VALUES
('Electricidad', 'Factura mensual de UTE'),
('Internet', 'Servicio de fibra óptica mensual'),
('Limpieza', 'Mantenimiento y limpieza de oficinas'),
('Software', 'Licencias de herramientas de desarrollo'),
('Capacitación', 'Cursos y formación profesional'),
('Marketing', 'Publicidad digital y redes sociales'),
('Papelería', 'Material de oficina'),
('Transporte', 'Movilidad del personal'),
('Eventos', 'Actividades de integración'),
('Equipamiento', 'Compra de hardware y dispositivos');

-- TABLA: USUARIOS
INSERT INTO Usuarios (Nombre, Apellido, Contrasena, Email_Email, Rol, EquipoId) VALUES
('Ana', 'Lopez', 'adm12345', 'analo@laempresa.com', 0, 31),
('Juan', 'Perez', 'juanpass', 'juaper@laempresa.com', 2, 32), 
('Lucia', 'Gomez', 'lucia123', 'lucgom@laempresa.com', 1, 33), 
('Pedro', 'Suarez', 'pedro123', 'pedsua@laempresa.com', 1, 34), 
('Sofia', 'Ramos', 'sofiaram', 'sofram@laempresa.com', 2, 35), 
('Carlos', 'Fernandez', 'carlos12', 'carfer@laempresa.com', 1, 36), 
('Laura', 'Mendez', 'lauramz1', 'laumen@laempresa.com', 1, 37), 
('Diego', 'Silva', 'diegos12', 'diesil@laempresa.com', 0, 38), 
('Valentina', 'Alvez', 'valealv1', 'valalv@laempresa.com', 1, 39), 
('Marcos', 'Gonzalez', 'marcos12', 'margon@laempresa.com', 2, 40);

-- TABLA: PAGOS
-- TABLA: PAGOS
INSERT INTO Pagos ( metodoPago, gastoId, usuarioId, Discriminator, Desde, Hasta, Description, FechaDePago, NumeroRecibo, MontoRestanteAPagar, MontoPago) 
VALUES
(1, 57, 29, 'Unico', NULL, NULL, 'Pago factura UTE marzo', '2025-03-10', 101, 0, 3200), 
(0, 58, 30, 'Recurrente', '2025-01-01', '2025-12-31', 'Servicio de internet anual', '2025-03-05', 102, 27000, 3000), 
(1, 59, 31, 'Unico', NULL, NULL, 'Limpieza oficinas febrero', '2025-02-15', 103, 0, 2500), 
(0, 60, 32, 'Unico', NULL, NULL, 'Licencia anual Visual Studio', '2025-01-20', 104, 0, 8500), 
(0, 61, 33, 'Recurrente', '2025-02-01', '2025-07-31', 'Curso semestral marketing', '2025-03-01', 105, 4000, 1000), 
(1, 62, 34, 'Unico', NULL, NULL, 'Campaña publicitaria marzo', '2025-03-12', 106, 0, 5800), 
(1, 63, 35, 'Unico', NULL, NULL, 'Compra insumos oficina', '2025-03-08', 107, 0, 1200), 
(1, 64, 36, 'Unico', NULL, NULL, 'Taxi a cliente', '2025-03-09', 108, 0, 2200), 
(0, 65, 37, 'Unico', NULL, NULL, 'Evento integración marzo', '2025-03-15', 109, 0, 7000), 
(0, 66, 38, 'Unico', NULL, NULL, 'Compra notebook equipo ventas', '2025-03-20', 110, 0, 15000); 

-- TABLA: REGISTROS (Auditoría)
INSERT INTO Registros (Accion, Fecha, usuarioId) VALUES
('Alta de gasto Electricidad', '2025-03-01', 29),
('Alta de gasto Internet', '2025-03-01', 29),
('Alta de gasto Limpieza', '2025-03-02', 29),
('Alta de gasto Software', '2025-03-02', 29),
('Alta de gasto Equipamiento', '2025-03-03', 29),
('Alta de usuario Lucía Gómez', '2025-03-04', 36),
('Alta de usuario Pedro Suarez', '2025-03-05', 36),
('Alta de pago único de Lucía Gómez', '2025-03-06', 29),
('Alta de pago recurrente de Juan Pérez', '2025-03-06', 36),
('Generación de informe mensual', '2025-03-10', 29);
