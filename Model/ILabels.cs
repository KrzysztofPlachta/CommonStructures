using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonStructures.Model
{
    public interface ILabels
    {
        public long ID { get; set; }
        public int ID_IHP_ETYKIETA { get; set; }
        public string? IHP_NAZWAETYKIETY { get; set; }
        public int? NUMERPOLA { get; set; }
        public int? PAPIER { get; set; }
        public int PAPIER_DLUGOSC { get; set; }
        public int PAPIER_SZEROKOSC { get; set; }
        public int? ID_TYPU { get; set; }
        public int? M { get; set; }
        public int? N { get; set; }
        public int? MARGINX { get; set; }
        public int? MARGINY { get; set; }
        public int? BLACKLINEHIGHT { get; set; }
        public int? BLACKLINEDISTANCE { get; set; }
        public int? GAPVERTICAL { get; set; }
        public int? GAPOFFSET { get; set; }
        public int? GAPHORIZONTAL { get; set; }
        public int? XOFFSET { get; set; }
        public int? REFERENCEX { get; set; }
        public int? REFERENCEY { get; set; }
        public int SPEED { get; set; }
        public int? CODEPAGE { get; set; }
        public int? DIRECTION { get; set; }
        public int? DENSITY { get; set; }
        public int COPIES { get; set; }
        public int? BARCODEHIGHT { get; set; }

        // Navigation properties (nie mapowane na widok, wypełniane przez dodatkowe zapytania)
        [NotMapped]
        public IEnumerable<IHP_ETYKIETA_POLADto>? LabelFields { get; set; }
        [NotMapped]
        public IEnumerable<PackLabel>? PackLabels { get; set; }
        [NotMapped]
        public IEnumerable<IHP_ETYKIETA_TablePack>? LabelTablePack { get; set; }
    }
}
