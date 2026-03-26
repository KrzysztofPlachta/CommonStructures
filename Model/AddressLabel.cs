using System;

namespace CommonStructures.Model
{
    public class AddressLabel : ILabelData
    {
        public int ID_IHP_WAGA_HISTORIA { get; set; }
        public int ID_IHP_POZDOK { get; set; }
        public int ID_IHP_KARTOTEKA { get; set; }
        public decimal WAGA { get; set; }
        public DateTime DATACZAS { get; set; }
        public int UZYTKOWNIK { get; set; }
        public string? NRPOJEMNIKA { get; set; }
        public int? ID_IHP_POJEMNIK { get; set; }

        public int CustomerId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyFullName { get; set; } = string.Empty;
        public int p3 { get; set; }
        public string BarCode { get; set; } = string.Empty;
        public string DeliveryStreetLocal { get; set; } = string.Empty;
        public string DeliveryCity { get; set; } = string.Empty;
        public string DeliveryZipCode { get; set; } = string.Empty;
        public int p11 { get; set; }
        public int p12 { get; set; }
        public string ZipCode { get; set; } = string.Empty;
        public int p14 { get; set; }
        public int p15 { get; set; }
        public string p16 { get; set; } = string.Empty;
        public int p17 { get; set; }
        public int p18 { get; set; }
        public string StreetLocal { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int p22 { get; set; }
        public int p23 { get; set; }
        public int p24 { get; set; }
        public string Field1 { get; set; } = string.Empty;
        public string Field2 { get; set; } = string.Empty;
        public string Field3 { get; set; } = string.Empty;
        public string Field4 { get; set; } = string.Empty;
        public string Field5 { get; set; } = string.Empty;
        public string Field6 { get; set; } = string.Empty;
        public string Field7 { get; set; } = string.Empty;
        public string Field8 { get; set; } = string.Empty;
        public string Field9 { get; set; } = string.Empty;
        public string Field10 { get; set; } = string.Empty;
        public int t_id_dok { get; set; }
    }
}
