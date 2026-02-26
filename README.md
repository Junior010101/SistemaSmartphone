# 📱 SistemaSmartphone

Sistema desenvolvido em **C#** com foco em modelagem orientada a objetos para representar o comportamento de smartphones e seus diferentes fabricantes. O projeto simula a criação e uso de aparelhos, aplicando conceitos como herança, abstração e polimorfismo.

> 📌 O diagrama de classe

![<alt-text>](./Imagens/image.png)

---

## 🛠️ Tecnologias e Ferramentas

- **SDK:** .NET 10.0  
- **Linguagem:** C#  
- **Paradigma:** Programação Orientada a Objetos (POO)

## 🏗️ Estrutura do Projeto

- `Program.cs:` Ponto de entrada da aplicação e simulação de instâncias de smartphones.
- `Models/Smartphone.cs:` Classe abstrata base que define propriedades e comportamentos comuns.
- `Models/Nokia.cs:` Implementação concreta da classe `Smartphone`.
- `Models/Iphone.cs:` Implementação concreta da classe `Smartphone`.

---

## ⚙️ Como executar

Clone o repositório:

~~~bash
git clone https://github.com/Junior010101/SistemaSmartphone.git
~~~

Navegue até a pasta do projeto:

~~~bash
cd src/SistemaSmartphone/
~~~

Execute a aplicação:

~~~bash
dotnet run
~~~

---

**Desenvolvido por [Junior010101](https://github.com/Junior010101)**
