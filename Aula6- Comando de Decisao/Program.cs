// Definir as constantes
const int DEZOITO = 18;
const int ZERO = 0;

// Escrevendo no console uma string pedindo a idade do usuario
Console.WriteLine("Qual a sua idade");

// Ler a resposta do usuario
string resposta = Console.ReadLine();

// Tenta transformar a string resposta em um int idade,
// atribui o resultado a uma variavel bool
bool ehValido = int.TryParse(resposta, out int idade);

// Verifica se a idade é maior ou igual a 18
if (ehValido)
{  
     if (idade >= 18)
     {
        Console.WriteLine("Usuário é maior de idade");
     }
     // Verifica se a idade é válida
     else if (idade < 0)
     {
        Console.WriteLine("Idade inválida");
     }
     //  Se for valida é menor que 18
     else
     {
        Console.WriteLine("Usuario é menor de idade");
     }
}
else
{
    Console.WriteLine("Valor informado não corresponde a um número inteiro");
}


