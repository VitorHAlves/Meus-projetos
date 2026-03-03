using System;
string [] palavras = new string [] {"Garp", "Rebecca", "Aokiji", "Buff", "Proezas"};
Random sorteio = new Random();

int EscolherPalavra()
{
    return sorteio.Next(0, palavras.Length);
}

int posicaoPalavra = EscolherPalavra();//sorteio a palavra
string palavra = palavras[posicaoPalavra].ToLower();// guardo ela numa variavel

char[] palavraEscondida = new char [palavra.Length];//crio a palavra escondida e preencho ela com *

for (int i = 0; i < palavraEscondida.Length; i++)
{
    palavraEscondida[i] = '*';
}


int erros = 0;
int maxErros = 5;
string letrasUsadas = "";// crio uma variável pra adicionar as letras usadas

while (erros < maxErros && new string(palavraEscondida) != palavra) // tenho q usar new string, pra fazer com que
{                                                                   // o meu vetor de char vire uma string para fazer a comparação
    Console.WriteLine("Palavra: "+ string.Join(" ",palavraEscondida));
    Console.WriteLine("Erros: " + erros + "/" + maxErros);
    Console.Write("Digite uma letra: ");

    string entrada = Console.ReadLine().ToLower();

    if (entrada.Length != 1)// trato se tem mais de uma letra na entrada
    {
        Console.WriteLine("Digite apenas UMA letra.");
        continue;//volta pro começo do while

    }

    char letra = entrada[0];
    if (!(letra >= 'a' && letra <= 'z'))// trato se aceita apenas letras
    {
        Console.WriteLine("Digite apenas letras.");
        continue;
    }

    if (letrasUsadas.Contains(letra))// trato se a letra digitada ja foi digitada antes
    {
        Console.WriteLine("Você ja digitou essa letra.");
        continue;
    }

    letrasUsadas += letra;// coloco a letra na variavel de letras usadas
    
    bool acertou = false; 
    for (int i = 0; i < palavra.Length; i++)// loop pra verificar se acertou
    
    {
        if (palavra[i] == letra)
        {
            palavraEscondida[i] = letra;
            acertou = true;
        }
    }

    if (!acertou)
    {
        erros++;
    }
}

if (new string(palavraEscondida) == palavra)
{
    Console.WriteLine("Você venceu!");
}
else
{
    Console.WriteLine($"Você perdeu! A palavra era: {palavra}");
}