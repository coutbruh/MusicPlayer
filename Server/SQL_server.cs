using Azure.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using static Proect_Numbero_1.bestie;
namespace Proect_Numbero_1.Server
{
    public class SQL_server : DbContext
    {
        /*  Получение Данных с бдшки  */ 
        /*  Получение Данных с бдшки  */
        public DbSet<User> Users { get; set; }
        public DbSet<DownloadMusic> DownloadsMusic { get; set; }

        public DbSet<Playlist> Playlists { get; set; }

        public DbSet<PlaylistTrack> PlaylistTracks { get; set; }

        public DbSet<FavoriteTrack> FavoriteTracks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            /*  Путь к бд    */
            //optionsBuilder.UseSqlServer("Server=DBSRV\\OV2025;Database=For_semestrPR_KonuhDA;TrustServerCertificate=True;Trusted_Connection=True;");
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-JOHDNJH;Initial Catalog=Kursovoi_projj_bd;TrustServerCertificate=True;Integrated Security=True;");
        }

        /*$@"Server=DBSRV\OV2025;AttachDbFilename={dbFilePath};Database=For_semestrPR_KonuhDA;Trusted_Connection=True;TrustServerCertificate=True;"*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { /*Настройка ключей для впф*/
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasKey(b => b.id);
            modelBuilder.Entity<DownloadMusic>()
               .HasKey(u => u.id);
            // Уникальные ограничения для избранных треков
            modelBuilder.Entity<FavoriteTrack>()
                .HasIndex(ft => new { ft.UserID, ft.TrackID })
                .IsUnique();

            // Уникальные ограничения для треков в плейлисте
            modelBuilder.Entity<PlaylistTrack>()
                .HasIndex(pt => new { pt.PlaylistID, pt.TrackID })
                .IsUnique();
        }
            

    }
}
