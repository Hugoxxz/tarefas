# tarefas

Este repositório contém uma aplicação ASP.NET Core MVC que calcula o IMC (Índice de Massa Corporal) no servidor.

## O que foi programado

- Um controller `ImcController` que recebe peso e altura do usuário.
- O cálculo do IMC é feito no controller, usando a fórmula `peso / (altura * altura)`.
- A view `Views/Imc/Index.cshtml` contém o formulário que envia os dados para o servidor.
- O resultado do IMC e a classificação (`Abaixo do peso`, `Peso normal`, `Sobrepeso`, `Obesidade`) são exibidos após o envio.

## Como executar

1. Abra o terminal na pasta do projeto.
2. Rode `dotnet restore`.
3. Rode `dotnet run`.
4. Acesse `http://localhost:5000/Imc`.

## Print da aplicação rodando

Abaixo está um print da página de cálculo de IMC em execução:

![Print da aplicação de IMC](imc-screenshot.png)

> A aplicação roda em `/Imc` e calcula o IMC no servidor com base no peso e altura informados.
