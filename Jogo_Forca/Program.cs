using System;
using System.Security.Cryptography;

namespace Jogo_Forca
{
    class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                string[] palavras = [
                    "ABACATE", "ABACAXI", "ACEROLA", "ACAI", "ARACA",
                "BACABA", "BACURI", "BANANA", "CAJA", "CAJU",
                "CARAMBOLA", "CUPUACU", "GRAVIOLA", "GOIABA", "JABUTICABA",
                "JENIPAPO", "MACA", "MANGABA", "MANGA", "MARACUJA",
                "MURICI", "PEQUI", "PITANGA", "PITAYA", "SAPOTI",
                "TANGERINA", "UMBU", "UVA", "UVAIA"
                ];

                int indiceAleatorio = RandomNumberGenerator.GetInt32(palavras.Length);
                string palavraSecreta = palavras[indiceAleatorio];
                char[] letrasCorretas = new char[palavraSecreta.Length];

                for (int i = 0; i < palavraSecreta.Length; i++)
                {
                    letrasCorretas[i] = '_';
                }

                int contadorErros = 0;
                bool jogadorAcertou = false;
                bool jogadorPerdeu = false;

                while (!jogadorAcertou && !jogadorPerdeu)
                {
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine("=================================================");
                    Console.WriteLine("                 JOGO DA FORCA                   ");
                    Console.WriteLine("=================================================");
                    Console.ResetColor();

                    if (contadorErros >= 4) Console.ForegroundColor = ConsoleColor.Red;
                    else Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine($"Erros cometidos: {contadorErros}/6");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    switch (contadorErros)
                    {
                        case 0:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 1:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 2:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |         |        ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 3:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |        /|        ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 4:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |        /|\       ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 5:
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |        /|\       ");
                            Console.WriteLine(@" |        /         ");
                            Console.WriteLine(@" |                  ");
                            Console.WriteLine(@"_|____              ");
                            break;
                        case 6:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(@" ___________        ");
                            Console.WriteLine(@" |/        |        ");
                            Console.WriteLine(@" |         O        ");
                            Console.WriteLine(@" |        /|\       ");
                            Console.WriteLine(@" |        / \       ");
                            Console.WriteLine(@" |      MORTO!      ");
                            Console.WriteLine(@"_|____              ");
                            break;
                    }
                    Console.ResetColor();

                    Console.WriteLine();
                    Console.Write("Palavra: ");
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    for (int i = 0; i < palavraSecreta.Length; i++)
                    {
                        Console.Write(letrasCorretas[i] + " ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("\n");

                    string letrasCorretasCompletas = new string(letrasCorretas);

                    if (palavraSecreta == letrasCorretasCompletas)
                    {
                        jogadorAcertou = true;
                        break;
                    }

                    if (contadorErros >= 6)
                    {
                        jogadorPerdeu = true;
                        break;
                    }

                    Console.Write("Digite uma letra: ");
                    string entrada = Console.ReadLine().ToUpper();

                    if (string.IsNullOrWhiteSpace(entrada)) continue;

                    char chute = entrada[0];
                    bool letraFoiEncontrada = false;

                    for (int i = 0; i < palavraSecreta.Length; i++)
                    {
                        if (chute == palavraSecreta[i])
                        {
                            letrasCorretas[i] = chute;
                            letraFoiEncontrada = true;
                        }
                    }

                    if (!letraFoiEncontrada)
                    {
                        contadorErros++;
                    }
                }

                Console.WriteLine("=================================================");
                if (jogadorAcertou)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("PARABÉNS! VOCÊ SOBREVIVEU!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"QUE PENA, VOCÊ FOI ENFORCADO!");
                    Console.WriteLine($"A palavra correta era: {palavraSecreta}");
                }
                Console.ResetColor();

                Console.WriteLine("=================================================");
                Console.Write("Digite V para Continuar ou X para Sair!");
                char opcao = Console.ReadKey().KeyChar;

                if (char.ToUpper(opcao) == 'X')
                {
                    Console.WriteLine("\nObrigado por jogar! Até a próxima!");
                    break;
                }
            }
        }
    }
}