namespace CommonStructures.Model
{
    public class PackLabel : IHP_WAGA_HISTORIADto
    {
        public int ID_IHP_ETYKIETA_POLA { get; set; }
        public int ID_IHP_ETYKIETA { get; set; }
         /// <summary>
        /// Suma wag dla danego pojemnika
        /// </summary>
        public decimal? WAGASUMA { get; set; }

        /// <summary>
        /// Numer pojemnika (klucz grupowania)
        /// </summary>
        public string? NRPOJEMNIKA { get; set; }

        /// <summary>
        /// Tara pojemnika
        /// </summary>
        public decimal? TARA { get; set; }

        /// <summary>
        /// Numer kontrahenta
        /// </summary>
        public int? NRKONTRAH { get; set; }

        /// <summary>
        /// Nazwa kontrahenta
        /// </summary>
        public string? NAZWA { get; set; }

        /// <summary>
        /// Miejscowość kontrahenta
        /// </summary>
        public string? MIEJSCOWOSC { get; set; }

        /// <summary>
        /// Kod pocztowy kontrahenta
        /// </summary>
        public string? KODPOCZTOWY { get; set; }

        /// <summary>
        /// Poczta kontrahenta
        /// </summary>
        public string? POCZTA { get; set; }

        /// <summary>
        /// Ulica kontrahenta
        /// </summary>
        public string? ULICA { get; set; }

        /// <summary>
        /// Numer domu kontrahenta
        /// </summary>
        public string? NRDOMU { get; set; }

        /// <summary>
        /// Numer lokalu kontrahenta
        /// </summary>
        public string? NRLOKALU { get; set; }

        /// <summary>
        /// Email kontrahenta
        /// </summary>
        public string? EMAIL { get; set; }

        /// <summary>
        /// Telefon kontrahenta
        /// </summary>
        public string? TELEFON { get; set; }
 
    }
}
