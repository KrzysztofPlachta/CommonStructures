using System;
using System.ComponentModel.DataAnnotations;

namespace CommonStructures.Model
{
    public class IHP_WAGA_HISTORIADto : ILabelData
    {
        public int ID_IHP_WAGA_HISTORIA { get; set; }

        [Required]
        public int ID_IHP_POZDOK { get; set; }

        [Required]
        public int ID_IHP_KARTOTEKA { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Waga musi być wartością dodatnią")]
        public decimal WAGA { get; set; }

        public DateTime DATACZAS { get; set; }

        [Required]
        public int UZYTKOWNIK { get; set; }

        public string? NRPOJEMNIKA { get; set; }

        public int? ID_IHP_POJEMNIK { get; set; }
    }
}
