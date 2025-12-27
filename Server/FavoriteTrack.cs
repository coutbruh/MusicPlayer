using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proect_Numbero_1.Server
{
    public class FavoriteTrack
    {
        [Key]
        public int FavoriteID { get; set; }
        public int UserID { get; set; }
        public int TrackID { get; set; }
        public DateTime AddedDate { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; }
        public virtual DownloadMusic Track { get; set; }
    }
}
