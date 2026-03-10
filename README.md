# 🎮 Jogo de Adivinhação em C#

Este é um projeto simples de **jogo de adivinhação desenvolvido em C# para console**.  
O objetivo do jogo é adivinhar o número secreto gerado aleatoriamente pelo sistema antes que as tentativas acabem.

---

## 🚀 Funcionalidades

- Sistema de **níveis de dificuldade**
- **Número aleatório seguro** gerado pelo sistema
- Controle de **tentativas**
- **Sistema de pontuação**
- Verificação de **números repetidos**
- Dicas informando se o número digitado é **maior ou menor** que o número secreto
- Opção de **jogar novamente**

---

## 🎯 Níveis de dificuldade

| Nível | Intervalo | Tentativas |
|------|-----------|-----------|
| Fácil | 1 - 20 | 10 |
| Médio | 1 - 50 | 5 |
| Difícil | 1 - 100 | 3 |

---

## 🕹️ Como jogar

1. Escolha um nível de dificuldade.
2. Digite um número dentro do intervalo informado.
3. O jogo informará se o número é **maior ou menor** que o número secreto.
4. Continue tentando até acertar ou acabar as tentativas.

---

## 🧠 Sistema de Pontuação

A pontuação começa em **1000 pontos**.

A cada erro, pontos são descontados com base na distância do número secreto:

- Diferença **≥ 10** → -100 pontos  
- Diferença **≥ 5** → -50 pontos  
- Diferença **< 5** → -20 pontos  

---

## 💻 Tecnologias utilizadas

- **C#**
- **.NET**
- Aplicação **Console**

---

## ▶️ Como executar o projeto

1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/seu-repositorio

2. Entre na Pasta do Projeto

cd jogoDaAdivinhacao.ConsoleApp

3. Execute o Projeto

dotnet run --project jogoDaAdivinhacao.ConsoleApp



# Este Projeto Foi Desenvolvido para praticar conceitos de:

- Estrtura de repetição
- Estruturas condicionais
- Arrays
- Lógica de Programação
- Manipulação de entrada do usuário
