// See https://aka.ms/new-console-template for more information

using BibliotecaDoJuan;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    private static void Main(string[] args)
    {
        int opcao = 0;
        Biblioteca MinhaBiblioteca = new Biblioteca();

        while (opcao != 8)
        {
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("              Bem Vindo A Minha Biblioteca            ");
            Console.WriteLine("                   Escolha Sua Ação                   ");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine(" 1 - Cadastrar Livro ");
            Console.WriteLine(" 2 - Alugar Livro ");
            Console.WriteLine(" 3 - Devolver Livro ");
            Console.WriteLine(" 4 - Listar Livro ");
            Console.WriteLine(" 5 - Listar Livros Disponiveis ");
            Console.WriteLine(" 6 - Remover Livro ");
            Console.WriteLine(" 7 - Relatório de Livros ");
            Console.WriteLine(" 8 - Sair ");
            Console.WriteLine("------------------------------------------------------");
            Console.Write(" Digite a Opção Desejada: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Digite o Titulo do Livro");
                    String Titulo = Console.ReadLine();
                    Console.WriteLine("Digite o Autor do Livro");
                    String Autor = Console.ReadLine();
                    MinhaBiblioteca.CadastrarLivro(Titulo, Autor);
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Digite o ID do Livro que Deseja Alugar");
                    int IDAlugar = int.Parse(Console.ReadLine());
                    MinhaBiblioteca.EmprestarLivro(IDAlugar);
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("Digite o ID do Livro que Deseja Devolver");
                    int IDDevolver = int.Parse(Console.ReadLine());
                    MinhaBiblioteca.DevolverLivro(IDDevolver);
                    break;
                case 4:
                    Console.Clear();
                    Console.WriteLine("------------------------------------------------------");
                    Console.WriteLine("             Listagem de Livros Cadastrados          ");
                    MinhaBiblioteca.MostrarLivros();

                    break;
                case 5:
                    Console.Clear();
                    MinhaBiblioteca.LivrosDisponiveis();
                    break;
                case 6:
                    Console.Clear();
                    Console.WriteLine("Digite o ID do Livro que Deseja Remover");
                    int IDRemover = int.Parse(Console.ReadLine());
                    MinhaBiblioteca.RemoverLivro(IDRemover);
                    break;
                case 7:
                    Console.Clear();
                    MinhaBiblioteca.RelatorioDeLivros();
                    break;
                case 8:
                    Console.Clear();
                    Console.WriteLine("--------------------------");
                    Console.WriteLine("          Saindo...");
                    Console.WriteLine("--------------------------");
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("------------------------------------------------------");
                    Console.WriteLine("               Opção Invalida! Tente Novamente        ");
                    Console.WriteLine("------------------------------------------------------");
                    break;

            }

            
            Console.WriteLine("Aperte ENTER para continuar");
            Console.ReadLine();
            Console.Clear ();

        }
    }
}
