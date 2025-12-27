using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
    public class PlaylistDto
    {   public int PlaylistID { get; set; }
        public string PlaylistName { get; set; }
        public string PlaylistImage { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TrackCount { get; set; }
    }
}
