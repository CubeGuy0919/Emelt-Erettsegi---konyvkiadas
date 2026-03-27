using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konyvkiadas
{
    internal class Kiadas
    {
        private int releaseDateYear;
        private byte releaseDateQuarter;
        private string language;
        private string description;
        private int instanceNum;
        public int ReleaseDateYear { get => releaseDateYear; set => releaseDateYear = value; }
        public byte ReleaseDateQuarter { get => releaseDateQuarter; set => releaseDateQuarter = value; }
        public string Language { get => language; set => language = value; }
        public string Description { get => description; set => description = value; }
        public int InstanceNum { get => instanceNum; set => instanceNum = value; }

        public Kiadas(string CSVLine)
        {
            string[] lineParts = CSVLine.Split(';');
            this.releaseDateYear = int.Parse(lineParts[0]);
            this.releaseDateQuarter = byte.Parse(lineParts[1]);
            this.language = lineParts[2];
            this.description = lineParts[3];
            this.instanceNum = int.Parse(lineParts[4]);
        }

        public override string ToString()
        {
            return $"{this.ReleaseDateYear}/{this.releaseDateQuarter}. {this.description}";
        }
    }
}
