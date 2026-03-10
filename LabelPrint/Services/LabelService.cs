using LabelPrint.Data;
using LabelPrint.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Services
{
    public class LabelService
    {
        private readonly SerialRepository _serialRepo;
        private readonly LabelRepository _labelRepo;

        public LabelService()
        {
            var db = new DbFactory();
            _serialRepo = new SerialRepository(db);
            _labelRepo = new LabelRepository(db);
        }

        public string GenerateLabel(string matCode, DateTime date, string serial)
        {
            string formattedDate = date.ToString("yyMMdd");
            string lastSix = matCode.Length >= 6
      ? matCode.Substring(matCode.Length - 6)
      : matCode;   // fallback if length < 6



            string fullCode = $"{lastSix}{formattedDate}{serial:D6}";

            _labelRepo.SaveLabel(matCode, serial, fullCode);

            return fullCode;
        }
    }

}
