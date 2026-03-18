using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDoJuan
{
    class Livro
    {
        //Atributo para Gerar ID Automaticamente
        public static int ContadorID  {get; set; }

       

        public int IdLivro;
        public String TituloLivro;
        public String AutorLivro;
        public int EstoqueLivro = 0;

        //Construtor da Classe Livro (Gerar ID Automaticamente)
        public Livro()
        {
            ContadorID += 1;
            IdLivro = ContadorID;
        }

        public void MostrarLivro()
        {
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("ID do Livro: " + IdLivro);
            Console.WriteLine("Titulo do Livro: " + TituloLivro);
            Console.WriteLine("Autor do Livro: " + AutorLivro);
            Console.WriteLine("Estoque do Livro: " + EstoqueLivro);
            Console.WriteLine("------------------------------------------------------");

        }

        public Boolean EmprestarLivro()
        {

            if (EstoqueLivro > 0)
            {

                EstoqueLivro -= 1;
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("             Livro Emprestado com Sucesso!            ");
                Console.WriteLine("------------------------------------------------------");
                return true;

            }
            else
            {
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("               Erro ao Emprestar Livro                ");
                Console.WriteLine("------------------------------------------------------");
                return false;

            }

        }


        public Boolean DevolverLivro(int ID)
        {

            EstoqueLivro += 1;
            return true;

        }




    }
}
