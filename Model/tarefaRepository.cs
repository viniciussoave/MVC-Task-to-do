using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class tarefaRepository
    {
        public List<tarefa> tarefaList;

        public tarefaRepository()
        {
            tarefaList = new List<tarefa>();
        }

        public bool Adicionar(tarefa tarefa)
        {
            if (tarefaList == null)
            {
                tarefaList = new List<tarefa>();
            }
            tarefaList.Add(tarefa);
            return true;
        }

        public List<tarefa> ListarTodas()
        {
            return tarefaList;
        }

        public tarefa ListarPorId(int id)
        {
            return tarefaList.FirstOrDefault(t => t.id == id);
        }

        public bool Atualizar(int id, string novaDescricao, bool novoConcluido)
        {
            var tarefa = ListarPorId(id);
            if (tarefa != null)
            {
                tarefa.descricao = novaDescricao;
                tarefa.concluido = novoConcluido;
                return true;
            }
            return false;
        }

        public bool Remover(int id)
        {
            var tarefa = ListarPorId(id);
            if (tarefa != null)
            {
                tarefaList.Remove(tarefa);
                return true;
            }
            return false;
        }

        public bool MarcarConcluida(int id)
        {
            var tarefa = ListarPorId(id);
            if (tarefa != null)
            {
                tarefa.concluido = true;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
