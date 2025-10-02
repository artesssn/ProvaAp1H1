using System.ComponentModel.DataAnnotations;

namespace ProvaDoH1.Models
{
    public class Visita
    {
        [Required(ErrorMessage = "RA é obrigatória")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "RAALUNO deve ter no máximo 6 caracteres")]
        public string RAALUNO { get; set; }

        [Required(ErrorMessage = " DataVisita é obrigatório")]
        [StringLength(7, ErrorMessage = "DataVisita deve ter no máximo 7 caracteres")]
        public DataType DataVisita { get; set; }

        [Required(ErrorMessage = "NrDoProjeto é obrigatório")]
        [StringLength(99, MinimumLength = 10, ErrorMessage = "NrDoProjeto deve ter ate no maximo  N99")]
        public string NrDoProjeto { get; set; }

        [Required(ErrorMessage = "DescriçaoDoProjeto é obrigatória")]
        [StringLength(5, MinimumLength = 0, ErrorMessage = "DescriçaoDoProjeto deve ter no máximo 100 caracteres")]
        public string Nota { get; set; }
    }
}
