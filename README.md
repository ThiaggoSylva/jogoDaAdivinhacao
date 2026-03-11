# 🎮 Jogo de Adivinhação em C#

Um jogo simples de **adivinhação de números** desenvolvido em **C# para console**, onde o jogador precisa descobrir um número secreto gerado aleatoriamente dentro de um número limitado de tentativas.

Este projeto foi criado com o objetivo de **praticar lógica de programação, estruturas de controle e manipulação de entrada do usuário**.

---

# 📌 Funcionalidades

- Sistema de **níveis de dificuldade**
- **Número aleatório seguro** utilizando `RandomNumberGenerator`
- Controle de **tentativas**
- Sistema de **pontuação**
- **Validação de números repetidos**
- Feedback indicando se o número digitado é **maior ou menor** que o número secreto
- Opção de **continuar jogando**

---

# 🎯 Níveis de Dificuldade

| Nível | Intervalo do Número | Tentativas |
|------|--------------------|-----------|
| Fácil | 1 a 20 | 10 |
| Médio | 1 a 50 | 5 |
| Difícil | 1 a 100 | 3 |

---

# 🧠 Regras do Jogo

1. O jogador escolhe o nível de dificuldade.
2. O sistema gera um **número secreto aleatório**.
3. O jogador deve tentar adivinhar o número.
4. A cada tentativa o jogo informa se o número digitado é:
   - **maior** que o número secreto
   - **menor** que o número secreto
5. O jogador não pode repetir números já digitados.
6. A pontuação diminui conforme a distância entre o chute e o número correto.
7. O jogo termina quando:
   - o jogador acerta o número
   - ou as tentativas acabam.

---

# 🏆 Sistema de Pontuação

O jogador inicia com **1000 pontos**.

A pontuação diminui conforme o erro:

| Diferença do Número | Pontos Perdidos |
|---------------------|----------------|
| 10 ou mais | -100 |
| 5 a 9 | -50 |
| 1 a 4 | -20 |

---

# ▶️ Como Executar o Projeto

### 1️⃣ Clone o repositório

```bash
git clone https://github.com/ThiaggoSylva/jogoDaAdivinhacao.git

2️⃣ Entre na pasta do projeto
cd jogoDaAdivinhacao

3️⃣ Execute a aplicação
dotnet run --project jogoDaAdivinhacao.ConsoleApp

🛠 Tecnologias Utilizadas

C#

.NET

Console Application

Biblioteca utilizada para gerar números aleatórios seguros:

using System.Security.Cryptography;


📂 Estrutura do Projeto

JogoAdivinhacao
│
├── Program.cs
└── README.md

📚 Conceitos Praticados

Este projeto utiliza diversos conceitos importantes de programação:

- Estruturas de repetição (while, for)

- Estruturas condicionais (if, switch)

- Arrays

- Validação de entrada

- Manipulação de strings

- Lógica de pontuação

- Geração de números aleatórios

👨‍💻 Autor

Thiago Silva

🔗 GitHub
https://github.com/ThiaggoSylva

🔗 LinkedIn
https://www.linkedin.com/in/thiaggo-sylva

📜 Licença

Este projeto é de uso livre para estudos e aprendizado.
