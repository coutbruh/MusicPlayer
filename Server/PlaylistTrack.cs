using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
   public class PlaylistTrack
    {
        public int PlaylistTrackID { get; set; }
        public int PlaylistID { get; set; }
        public int TrackID { get; set; }
        public DateTime AddedDate { get; set; }

        // Навигационные свойства
        public virtual Playlist Playlist { get; set; }
        public virtual DownloadMusic Track { get; set; }
    }
}
