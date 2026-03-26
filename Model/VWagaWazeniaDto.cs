using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommonStructures.Model
{
    /// <summary>
    /// DTO dla danych do wydruku etykiety ważenia (pojedynczego)
    /// Zawiera konfigurację etykiety oraz dane pojedynczego ważenia z pełnymi danymi kontrahenta, produktu i dokumentu
    /// </summary>
    public class VWagaWazeniaDto : ILabels, ILabelData
    {
        public long ID { get; set; }

        // Dane ważenia - główne pole (tak jak w API DTO)
        public int ID_IHP_HISTORIA_WAZENIA { get; set; }
        public int ID_IHP_POZDOK { get; set; }
        public int ID_IHP_KARTOTEKA { get; set; }
        public decimal WAGA { get; set; }
        public DateTime DATACZAS { get; set; }
        public int UZYTKOWNIK { get; set; }
        public string? NRPOJEMNIKA { get; set; }
        public int? ID_IHP_POJEMNIK { get; set; }

        // Implementacja ILabelData - alias dla ID_IHP_WAGA_HISTORIA (property mapping)
        [NotMapped]
        public int ID_IHP_WAGA_HISTORIA
        {
            get => ID_IHP_HISTORIA_WAZENIA;
            set => ID_IHP_HISTORIA_WAZENIA = value;
        }

        // Pola etykiety (konfiguracja wydruku)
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

        // Dane produktu (z tabeli IHP_KARTOTEKA)
        public string? INDEKS { get; set; }
        public string? NAZWASKR { get; set; }
        public string? NAZWADL { get; set; }
        public string? UWAGI { get; set; }
        public string? KODEAN { get; set; }

        // Dane pozycji dokumentu (z tabeli IHP_POZDOK)
        public int? LP { get; set; }
        public string? NAZWASKRPOZ { get; set; }
        public decimal? CENANETTO { get; set; }
        public decimal? CENABRUTTO { get; set; }
        public decimal? WARTNETTO { get; set; }
        public decimal? WARTBRUTTO { get; set; }

        // Dane dokumentu (z tabeli IHP_NAGLDOK)
        public string? NRDOKWEW { get; set; }
        public DateTime? TERMINREALIZ { get; set; }

        // Dane kontrahenta (z tabeli IHP_KONTRAHENT)
        public int? NRKONTRAH { get; set; }
        public string? NIP { get; set; }
        public string? NAZWA { get; set; }
        public string? NAZWAPELNA { get; set; }
        public string? MIEJSCOWOSC { get; set; }
        public string? KODPOCZTOWY { get; set; }
        public string? POCZTA { get; set; }
        public string? ULICA { get; set; }
        public string? NRDOMU { get; set; }
        public string? NRLOKALU { get; set; }
        public string? EMAIL { get; set; }
        public string? TELEFON { get; set; }
        public string? TELKOM { get; set; }

        // Navigation property - pola etykiety
        [NotMapped]
        public IEnumerable<IHP_ETYKIETA_POLADto>? LabelFields { get; set; }

        // Dla etykiety ważenia nie używamy PackLabels (to jest dla pojemników - kolekcja ważeń)
        // Zamiast tego dane pojedynczego ważenia są bezpośrednio w DTO
        [NotMapped]
        public IEnumerable<PackLabel>? PackLabels { get; set; }

        [NotMapped]
        public IEnumerable<IHP_ETYKIETA_TablePack>? LabelTablePack { get; set; }
    }
}
