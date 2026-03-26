using System.ComponentModel.DataAnnotations;

namespace CommonStructures.Model
{
    public class IHP_ETYKIETA_TablePack
    {
        public string? INDEKS { get; set; }
        public string? NAZWA { get; set; }
        public decimal? WAGA { get; set; }
        public int? UZYTKOWNIK { get; set; }

    }
     

    public class IHP_ETYKIETA_POLADto
    {
        public int ID_IHP_ETYKIETA_POLA { get; set; }

        [Required(ErrorMessage = "ID etykiety jest wymagane")]
        public int ID_IHP_ETYKIETA { get; set; }

        [StringLength(500, ErrorMessage = "Nazwa pola nie może być dłuższa niż 500 znaków")]
        public string? IHP_POLENAZWA { get; set; }

        /// <summary>
        /// Opis pola - używany jako tekst wyświetlany na etykiecie (np. dla typu Napis)
        /// oraz jako nagłówek kolumny w tabeli
        /// </summary>
        public string? IHP_POLEOPIS { get; set; }

        [StringLength(100, ErrorMessage = "Typ pola nie może być dłuższy niż 100 znaków")]
        public string? IHP_POLE_TYP { get; set; }

        public int? ID_IHP_ETYKIETA_POLADEF { get; set; }

        public short? NOEXPRESSION { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        public short? BARCODETYPE { get; set; }

        public int BARCODEHIGHT { get; set; }

        public short? BARCODEMODE { get; set; }

        public short? HUMAN { get; set; }

        public short? NARROW { get; set; }

        public short? WIDE { get; set; }

        public int NOFONT { get; set; }

        [StringLength(64, ErrorMessage = "Opis czcionki nie może być dłuższy niż 64 znaki")]
        public string? FONTDESC { get; set; }

        public short? TEXTMODE { get; set; }

        public short? ROTATE { get; set; }

        public int XMUL { get; set; }

        public int YMUL { get; set; }

        public short? JUSTIFICATION { get; set; }

        public int? OPTIONS { get; set; }

        [StringLength(100, ErrorMessage = "Ścieżka do obrazka nie może być dłuższa niż 100 znaków")]
        public string? PICTURE { get; set; }
    
        public short? FORMAT { get; set; }

        // Ellipse properties
        public int? BORDER_THICKNESS { get; set; }

        [StringLength(1, ErrorMessage = "Kolor obramowania musi być pojedynczym znakiem (B lub W)")]
        public string? BORDER_COLOR { get; set; } // 'B' = Black, 'W' = White

        // Opcjonalne: nazwa definicji pola (do wyświetlania)
        public string? PolaDef_Nazwa { get; set; }
    }
}
