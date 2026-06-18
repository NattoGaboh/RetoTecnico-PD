namespace RetoTecnicoPD.Models
{
    public class UpdateBookRequest
    {
        public string? Title { get; set; }

        public string? Author { get; set; }

        public string? Description { get; set; }

        public BookStatus? Status { get; set; }
    }
}
