using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonStructures.Model
{
    public class Labels
    {
        public int LabelId { get; set; }	 
	    public string? LabelName { get; set; }
    	public int NoFields { get; set; }
        public int Paper { get; set; }
        public int SizeLength { get; set; }
        public int SizeWidth { get; set; }
        public int TypeId { get; set; }
        public int M { get; set; }
        public int N { get; set; }
        public int MarginX { get; set; }
        public int MarginY { get; set; }
        public int BlackLineHight { get; set; }
        public int BlacKLineDistance { get; set; }
        public int GapVertical { get; set; }
        public int GapOffset { get; set; }
        public int GapHorizontal { get; set; }
        public int Offset { get; set; }
        public int ReffereceX { get; set; }
        public int ReffereceY { get; set; }
        public int Speed { get; set; }
        public int CodePage { get; set; }
        public int Direction { get; set; }
        public int Densiity { get; set; }
        public int Copies { get; set; }
        public int BarCodeHight { get; set; }
        public int PrinterId { get; set; }

    }
}
