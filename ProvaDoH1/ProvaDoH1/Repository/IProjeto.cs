namespace ProvaDoH1.Repository
{
    public class Projeto
    {
        private readonly List<Projeto> _projetos = new List<Projeto>();
        private readonly List<Visita> _visitas = new List<Visita>();

        public Projeto AdicionarProjeto(Projeto projeto)
        {
            if (_projetos.Any(p => p.NrDoProjeto == projeto.NrDoProjeto))
            {
                throw new Exception("Já existe um projeto com este número.");
            }

            _projetos.Add(projeto);
            return projeto;
        }

        public List<Projeto> ObterTodosProjetos()
        {
            return _projetos;
        }

        public List<Visita> RegistrarVisita(Visita visita)
        {
            _visitas.Add(visita);
            return _visitas;
        }

        public List<Visita> ObterVisitasPorNumeroProjeto(int numeroProjeto)
        {
            return _visitas.Where(v => v.NroProjeto == numeroProjeto).ToList();
        }
    }
}


