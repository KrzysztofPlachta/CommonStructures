using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonStructures.Model
{

    public class LabelFields
    {
        public int LabelFieldsId { get; set; }
        public string Descryption { get; set; }
        public int LabelId { get; set; }
        public int? Type { get; set; }
        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int BarCodeType { get; set; }
        public int BarCodeHight { get; set; }
        public int BarCodemode { get; set; }
        public int Human { get; set; }
        public int Narrow { get; set; }
        public int Wide { get; set; }
        public int NoFont { get; set; }
        public string FontDesc { get; set; }
        public int TextMode { get; set; }
        public int Rotate { get; set; }
        public int Xmul { get; set; }
        public int Ymul { get; set; }
        public int Justification { get; set; }
        public int Options { get; set; }
        public string Picture { get; set; }
        public int? Format { get; set; }
    }
}
