using System;

// 1. TIPOS NUMÉRICOS 
int idade = 25;                            
long populacaoMundial = 8000000000L;       
float altura = 1.75f;                       
double preco = 29.99;                      
decimal salario = 4500.50m;                

// 2. TIPOS DE TEXTO E CARACTERES
char inicial = 'R';                         
string nomeCompleto = "Rodrigo Silva";      

// 3. TIPO LÓGICO 
bool estaAtivo = true;                    

Console.WriteLine("--- Exemplo de Tipos de Dados em C# ---");
Console.WriteLine($"Nome: {nomeCompleto} (Inicial: {inicial})");
Console.WriteLine($"Idade: {idade} anos");
Console.WriteLine($"Altura: {altura}m");
Console.WriteLine($"Saldo atual: R$ {salario}");
Console.WriteLine($"Status do usuário: {(estaAtivo ? "Ativo" : "Inativo")}");