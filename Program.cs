// while (true)
// {
//     Console.WriteLine("Entre com o número(clique 0 para sair)");
//     int resposta = int.Parse(Console.ReadLine());

//     if (resposta == 0)
//     {
//         break;
//     }

//     int começarDoZero = 0;
//     bool[] verificador = new bool[resposta];
//     for (int i = 1; i < resposta + 1; i++)
//     {
//         if (resposta % i == 0)
//         {
//             verificador[começarDoZero] = true;
//         }
//         else
//         {
//             verificador[começarDoZero] = false;
//         }
//         começarDoZero++;
//     }
//     int contador = 0;
//     for (int i = 0; i < resposta; i++)
//     {
//         if (verificador[i] == true)
//         {
//             contador++;
//         }
//     }
//     if (contador == 2)
//     {
//         Console.WriteLine("Este número é primo");
//     }
//     else
//     {
//         Console.WriteLine("Este número não é primo");
//     }
// }

