using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
    public class PlaylistTrackDto
    {
        public int PlaylistTrackID { get; set; }
        public int TrackID { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string FilePath { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
