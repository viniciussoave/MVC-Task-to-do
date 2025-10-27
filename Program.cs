using Model;
using View;
using Controller;

namespace SeuProjeto
{
    class Program
    {
        static void Main(string[] args)
        {
            tarefaRepository repository = new tarefaRepository();
            TarefaView view = new TarefaView();
            TarefaController controller = new TarefaController(view, repository);

            controller.Iniciar();
        }
    }
}