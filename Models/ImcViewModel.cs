namespace Tarefas.Models
{
    public class ImcViewModel
    {
        public decimal Peso { get; set; }
        public decimal Altura { get; set; }
        public decimal Imc { get; set; }
        public string? Classificacao { get; set; }
    }
}
