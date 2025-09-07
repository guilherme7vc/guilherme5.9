CREATE DATABASE EmpresaDB;
USE EmpresaDB;

-- Tabela Clientes
CREATE TABLE Clientes (
IdCliente INT PRIMARY KEY AUTO_INCREMENT,
Nome VARCHAR(100),
Cidade VARCHAR(100)
);

-- Tabela Pedidos
CREATE TABLE Pedidos (
IdPedido INT PRIMARY KEY AUTO_INCREMENT,
IdCliente INT,
DataPedido DATE,
Valor DECIMAL(10,2),
FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);

-- Inserindo clientes
INSERT INTO Clientes (Nome, Cidade) VALUES
('Ana Souza', 'Rio de Janeiro'),
('Carlos Pereira', 'São Paulo'),
('Fernanda Lima', 'Belo Horizonte'),
('João Almeida', 'Curitiba'),
('Mariana Santos', 'Rio de Janeiro'),
('Paulo Oliveira', 'Salvador'),
('Renata Castro', 'Porto Alegre'),
('Thiago Mendes', 'São Paulo');

-- Inserindo pedidos
INSERT INTO Pedidos (IdCliente, DataPedido, Valor) VALUES
(1, '2024-12-15', 500.00),
(2, '2025-01-10', 1500.00),
(2, '2025-03-22', 700.00),
(3, '2025-05-05', 300.00),
(3, '2025-06-10', 800.00),
(3, '2025-08-01', 1200.00),
(3, '2025-09-01', 200.00),
(4, '2025-02-14', 950.00),
(5, '2024-11-20', 400.00),
(6, '2025-03-03', 2500.00),
(7, '2025-04-25', 1000.00),
(8, '2025-01-30', 300.00),
(8, '2025-07-12', 600.00);


SELECT Nome FROM Clientes;
SELECT Nome, Cidade
FROM Clientes
WHERE Cidade <> 'Rio de Janeiro';
SELECT *
FROM Pedidos
ORDER BY Valor DESC;
SELECT *
FROM Pedidos
WHERE YEAR(DataPedido) = 2025;
SELECT c.Nome, COUNT(p.IdPedido) AS QuantidadePedidos
FROM Clientes c
LEFT JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;
SELECT c.Nome, SUM(p.Valor) AS TotalGasto
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;
SELECT c.Nome, SUM(p.Valor) AS TotalGasto
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;
SELECT c.Nome
FROM Clientes c
LEFT JOIN Pedidos p ON c.IdCliente = p.IdCliente
WHERE p.IdPedido IS NULL;
SELECT c.Nome, MAX(p.Valor) AS MaiorPedido
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;
SELECT c.Nome, AVG(p.Valor) AS MediaPedidos
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome
HAVING COUNT(p.IdPedido) > 3;
SELECT DISTINCT c.Nome, p.Valor
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
WHERE p.Valor > (SELECT AVG(Valor) FROM Pedidos);
SELECT c.Nome, SUM(p.Valor) AS TotalGasto
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome
ORDER BY TotalGasto DESC
LIMIT 5;
