using System;
using System.Collections.Generic;
using Model;

namespace View
{
    public class TarefaView
    {
        public TarefaView()
        {
        }

        public void ExibirMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("=== Gerenciador de Tarefas ===");
            Console.WriteLine("1. Adicionar Tarefa");
            Console.WriteLine("2. Listar Todas as Tarefas");
            Console.WriteLine("3. Atualizar Tarefa");
            Console.WriteLine("4. Remover Tarefa");
            Console.WriteLine("5. Marcar Tarefa como Concluída");
            Console.WriteLine("6. Sair");
            Console.Write("Escolha uma opção: ");
        }

        public int ObterOpcaoMenu()
        {
            if (int.TryParse(Console.ReadLine(), out int opcao))
            {
                return opcao;
            }

            ExibirMensagem("Opção inválida. Tente novamente.");
            return 0; // Retorna 0 como opção inválida
        }

        public void ListarTarefas(List<tarefa> tarefas)
        {
            Console.WriteLine("\n--- Lista de Tarefas ---");
            if (tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa cadastrada.");
            }
            else
            {
                foreach (var item in tarefas)
                {
                    string status = item.concluido ? "X" : " ";
                    Console.WriteLine($"[{status}] ID: {item.id} - {item.descricao}");
                }
            }
            AguardarEnter();
        }

        public void ExibirMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
        }

      
        public string ObterDescricaoNovaTarefa()
        {
            Console.Write("Digite a descrição da nova tarefa: ");
            return Console.ReadLine();
        }

        public int ObterIdTarefa(string acao)
        {
            while (true)
            {
                Console.Write($"Digite o ID da tarefa que deseja {acao}: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    return id;
                }
                ExibirMensagem("ID inválido. Por favor, digite um número.");
            }
        }

        public string ObterNovaDescricao(string descricaoAntiga)
        {
            Console.WriteLine($"Descrição atual: {descricaoAntiga}");
            Console.Write("Digite a nova descrição (ou deixe em branco para manter): ");
            string novaDescricao = Console.ReadLine();

            // Se o usuário não digitar nada, retorna a descrição antiga
            return string.IsNullOrEmpty(novaDescricao) ? descricaoAntiga : novaDescricao;
        }

        public bool ObterNovoStatus(bool statusAntigo)
        {
            Console.WriteLine($"Status atual: {(statusAntigo ? "Concluída" : "Pendente")}");
            Console.Write("Mudar status para 'Concluída'? (s/n): ");
            string input = Console.ReadLine().ToLower();

            if (input == "s") return true;
            if (input == "n") return false;

            // Se o usuário digitar outra coisa, mantém o status antigo
            return statusAntigo;
        }

        // Método utilitário para pausar a tela
        public void AguardarEnter()
        {
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
        }
    }
}