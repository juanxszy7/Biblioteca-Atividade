using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDoJuan
{
    class Biblioteca
    {

        public List<Livro> Livros = new List<Livro>();


        public void CadastrarLivro(String Titulo, String Autor)
        {

            

            Livro NovoLivro = new Livro();

            NovoLivro.TituloLivro = Titulo;
            NovoLivro.AutorLivro = Autor;
            NovoLivro.EstoqueLivro += 1;

            Livros.Add(NovoLivro);

        }

        public void MostrarLivros()
        {
            if (Livros.Count == 0)
            {

                Console.WriteLine("-----------------------------------------------------");
                Console.WriteLine("         Não há livros cadastradas no sistema.");
                Console.WriteLine("-----------------------------------------------------");

            }
            else
            {

                foreach (Livro livro in Livros)
                {
                    livro.MostrarLivro();
                }

            }

            
        }

        public Livro BuscarLivro(int ID)
        {

            return Livros.Find(l => l.IdLivro == ID);

        }

        public void RemoverLivro(int ID)
        {
            Livro livro = BuscarLivro(ID);

            if (livro != null)
            {
                Livros.Remove(livro);
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("             Livro Removido com sucesso               ");
                Console.WriteLine("------------------------------------------------------");
            }
            else
            {
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("               Erro ao Remover Livro                  ");
                Console.WriteLine("------------------------------------------------------");
            }
        }

        public void EmprestarLivro(int ID)
        {
            Livro livro = BuscarLivro(ID);
            if (livro != null)
            {
                livro.EmprestarLivro();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("        Erro! Esse Livro Não Existe No Sistema        ");
                Console.WriteLine("------------------------------------------------------");
            }
        }

        public void DevolverLivro(int ID)
        {
            Livro livro = BuscarLivro(ID);
            if (livro != null)
            {
                livro.DevolverLivro(ID);
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("             Livro Devolvido com Sucesso              ");
                Console.WriteLine("------------------------------------------------------");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("        Erro! Esse Livro Não Existe No Sistema        ");
                Console.WriteLine("------------------------------------------------------");
            }
        }

        public void LivrosDisponiveis()
        {
            List<Livro> livrosDisponiveis = Livros.Where(l => l.EstoqueLivro > 0).ToList();
            if (livrosDisponiveis.Count == 0)
            {
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("         Não há livros disponíveis para empréstimo.    ");
                Console.WriteLine("------------------------------------------------------");
            }
            else
            {
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("           Livros Disponíveis para Empréstimo         ");
                Console.WriteLine("------------------------------------------------------");
                foreach (Livro livro in livrosDisponiveis)
                {
                    livro.MostrarLivro();
                }
            }
        }

        public void RelatorioDeLivros()
        {

            MostrarLivros();
            LivrosDisponiveis();

        }


    }
}
