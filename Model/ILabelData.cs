using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonStructures.Model
{
    public interface ILabelData
    {
        // Pola etykiety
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
