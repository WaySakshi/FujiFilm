using System.ComponentModel.DataAnnotations;

namespace FujiFilmModel.EncryptModel
{
    public class EncryptViewModel
    {
        [Key]
        public int Id { get; set; }
        public string Param1 { get; set; }
        public string Param2 { get; set; }
        public string Param3 { get; set; }
        public string Param4 { get; set; }
        public string Param5 { get; set; }

        // Output
        public string Result { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsPrinted { get; set; } = false;
    }
}
