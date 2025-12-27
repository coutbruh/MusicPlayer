using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
    public class DownloadMusic
    {
        public int id { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public required string FilePath { get;set; }
        public string Title { get; set; }

    }
}
