using System.ComponentModel.DataAnnotations;

namespace ProvaDoH1.Models
{
    public class Projeto
    {
        [Required(ErrorMessage = "Nome é obrigatória")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nome deve ter no máximo 50 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage =" Email é obrigatório")]
        [StringLength(50, ErrorMessage = "Email deve ter no máximo 50 caracteres")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Turma é obrigatório")]
        [StringLength(8, MinimumLength = 1, ErrorMessage = "Turma deve ter no máximo 8 caracteres")]
        public string Turma { get; set; }

        [Required(ErrorMessage = "DescriçaoDoProjeto é obrigatória")]
        [StringLength(500, ErrorMessage = "DescriçaoDoProjeto deve ter no máximo 500 caracteres")]
        public string DescriçaoDoProjeto { get; set; }

        [Required(ErrorMessage = "NrDoProjeto é obrigatório")]
        [StringLength(99, MinimumLength = 10, ErrorMessage = "NrDoProjeto deve ter ate no maximo  N99" )]
        public string NrDoProjeto { get; set; }
    }
}
