using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
    public class Playlist
    {
        public int PlaylistID { get; set; }
        public string PlaylistName { get; set; }
        public string PlaylistImage { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedDate { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; }
        public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
    }
}
