using Model;
using View;
using System;
using System.Collections.Generic;

namespace Controller
{
    public class TarefaController
    {
        private readonly TarefaView _view;
        private readonly tarefaRepository _repository;
        private int _proximoId = 1;

        public TarefaController(TarefaView view, tarefaRepository repository)
        {
            _view = view;
            _repository = repository;
        }

        public void Iniciar()
        {
            while (true)
            {
                _view.ExibirMenuPrincipal();
                int opcao = _view.ObterOpcaoMenu();

                switch (opcao)
                {
                    case 1:
                        AdicionarTarefa();
                        break;
                    case 2:
                        ListarTarefas();
                        break;
                    case 3:
                        AtualizarTarefa();
                        break;
                    case 4:
                        RemoverTarefa();
                        break;
                    case 5:
                        MarcarTarefaComoConcluida();
                        break;
                    case 6:
                        _view.ExibirMensagem("Saindo do programa. Até mais!");
                        return;
                    default:
                        _view.ExibirMensagem("Opção inválida. Tente novamente.");
                        _view.AguardarEnter();
                        break;
                }
            }
        }

        private void AdicionarTarefa()
        {
            string descricao = _view.ObterDescricaoNovaTarefa();

            if (string.IsNullOrWhiteSpace(descricao))
            {
                _view.ExibirMensagem("A descrição não pode ser vazia.");
                _view.AguardarEnter();
                return;
            }

            tarefa novaTarefa = new tarefa
            {
                id = _proximoId,
                descricao = descricao,
                concluido = false
            };

            _repository.Adicionar(novaTarefa);
            _proximoId++;

            _view.ExibirMensagem("Tarefa adicionada com sucesso!");
            _view.AguardarEnter();
        }

        private void ListarTarefas()
        {
            List<tarefa> tarefas = _repository.ListarTodas();
            _view.ListarTarefas(tarefas);
        }

        private void AtualizarTarefa()
        {
            int id = _view.ObterIdTarefa("atualizar");
            tarefa tarefaExistente = _repository.ListarPorId(id);

            if (tarefaExistente == null)
            {
                _view.ExibirMensagem("Erro: Tarefa não encontrada.");
            }
            else
            {
                string novaDesc = _view.ObterNovaDescricao(tarefaExistente.descricao);
                bool novoStatus = _view.ObterNovoStatus(tarefaExistente.concluido);

                _repository.Atualizar(id, novaDesc, novoStatus);
                _view.ExibirMensagem("Tarefa atualizada com sucesso!");
            }
            _view.AguardarEnter();
        }

        private void RemoverTarefa()
        {
            int id = _view.ObterIdTarefa("remover");
            bool sucesso = _repository.Remover(id);

            if (sucesso)
            {
                _view.ExibirMensagem("Tarefa removida com sucesso!");
            }
            else
            {
                _view.ExibirMensagem("Erro: Tarefa não encontrada.");
            }
            _view.AguardarEnter();
        }

        private void MarcarTarefaComoConcluida()
        {
            int id = _view.ObterIdTarefa("marcar como concluída");
            bool sucesso = _repository.MarcarConcluida(id);

            if (sucesso)
            {
                _view.ExibirMensagem("Tarefa marcada como concluída!");
            }
            else
            {
                _view.ExibirMensagem("Erro: Tarefa não encontrada.");
            }
            _view.AguardarEnter();
        }
    }
}