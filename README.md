# 📘 Desafios em C# – Fundamentos

Este projeto contém uma série de exercícios práticos em C# focados nos fundamentos da linguagem, incluindo:

- Estruturas condicionais (if / else)

- Listas (List<T>)

- Entrada de dados pelo console

- Conversão de tipos

- Controle de fluxo com switch

## 🧠 O que o programa faz

O código executa três tarefas principais:

## 1️⃣ Verificação de nota

Define uma variável ```notaMedia``` e verifica se o aluno foi aprovado ou não.

```int notaMedia = 4;```

Se o valor for maior ou igual a 5, o programa mostra:

```Nota suficiente para aprovação```

Caso contrário:

```Nota não suficiente para aprovação```

## 2️⃣ Lista de linguagens de programação

Cria uma lista contendo algumas linguagens populares:

```List<string> linguagens = new List<string>()
{
    "Java", "Python", "C#", "JavaScript", "C++", "Lua"
};
```
Depois, o programa exibe a linguagem que está na posição 2 da lista:

```Console.WriteLine(linguagens[2]);```

Resultado:

```C#```

## 3️⃣ Seleção de linguagem pelo usuário

O programa pede para o usuário digitar um número e usa esse número para acessar uma posição da lista.

Exemplo de entrada:

```Digite um número: 3```

Saída:

```JavaScript```

O acesso é feito usando um switch:

```switch (numeroEscolhidoInt)
{
    case 0: Console.WriteLine(linguagens[0]); break;
    case 1: Console.WriteLine(linguagens[1]); break;
    case 2: Console.WriteLine(linguagens[2]); break;
    case 3: Console.WriteLine(linguagens[3]); break;
    case 4: Console.WriteLine(linguagens[4]); break;
    case 5: Console.WriteLine(linguagens[5]); break;
    default: Console.WriteLine("Opção inválida"); break;
}
```
Se o número digitado não existir na lista, o programa mostra:

```Opção inválida```

## 🛠️ Tecnologias usadas

- C#

- .NET

- Console Application
