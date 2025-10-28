using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class tarefa
    {
        public int id { get; set; }
        public string descricao { get; set; }
        public bool concluido { get; set; }

        override
            public string ToString()
        {
            return $"{id}. Descrição: {descricao}, Concluído: {concluido}";
        }
    }
}
