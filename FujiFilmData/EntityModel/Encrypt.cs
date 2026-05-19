using System.ComponentModel.DataAnnotations;

namespace FujiFilmData.EntityModel
{
    public class Encrypt
    {
        public int Id { get; set; }
        public string? Param1 { get; set; }
        public string? Param2 { get; set; }
        public string? Param3 { get; set; }
        public string? Param4 { get; set; }
        public string? Param5 { get; set; }
        public string? Result { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsPrinted { get; set; } = false;
    }
}
