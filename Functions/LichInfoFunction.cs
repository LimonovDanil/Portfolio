using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Portfolio.DB;

namespace Portfolio.Functions
{
    public class LichInfoFunction
    {
        public static ObservableCollection<LichnayaInfo> LichInfo { get; set; }
        public static ObservableCollection<LichnayaInfo> GetLichInfo()
        {
            return new ObservableCollection<LichnayaInfo>(DBClass.connect.LichnayaInfo.ToList());
        }
    }
}
