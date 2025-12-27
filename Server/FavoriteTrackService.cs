using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Proect_Numbero_1.Server
{
  public class FavoriteTrackService
    {
        private readonly SQL_server _context;
        private readonly int _currentUserId;

        public FavoriteTrackService(SQL_server context, int currentUserId)
        {
            _context = context;
            _currentUserId = currentUserId;
        }
        public async Task<bool> AddToFavoritesAsync(int trackId)
        {
            try
            {
                // Проверяем, не добавлен ли уже трек
                var exists = await _context.FavoriteTracks
                    .AnyAsync(ft => ft.UserID == _currentUserId && ft.TrackID == trackId);

                if (exists)
                    return false;

                var favorite = new FavoriteTrack
                {
                    UserID = _currentUserId,
                    TrackID = trackId,
                    AddedDate = DateTime.Now
                };

                _context.FavoriteTracks.Add(favorite);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding to favorites: {ex.Message}");
                return false;
            }

        }

        // Удалить трек из избранного
        public async Task<bool> RemoveFromFavoritesAsync(int trackId)
        {
            try
            {
                var favorite = await _context.FavoriteTracks
                    .FirstOrDefaultAsync(ft => ft.UserID == _currentUserId && ft.TrackID == trackId);

                if (favorite == null)
                    return false;

                _context.FavoriteTracks.Remove(favorite);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing from favorites: {ex.Message}");
                return false;
            }
        }
        // Получить все избранные треки пользователя
        public async Task<List<FavoriteTrackDto>> GetUserFavoritesAsync()
        {
            return await _context.FavoriteTracks
                .Where(ft => ft.UserID == _currentUserId)
                .Include(ft => ft.Track)
                .OrderByDescending(ft => ft.AddedDate)
                .Select(ft => new FavoriteTrackDto
                {
                    FavoriteID = ft.FavoriteID,
                    TrackID = ft.TrackID,
                    Title = ft.Track.Title,
                    Artist = ft.Track.Artist,
                    Album = ft.Track.Album,
                    FilePath = ft.Track.FilePath,
                    AddedDate = ft.AddedDate
                })
                .ToListAsync();
        }
        // Проверить, находится ли трек в избранном
        public async Task<bool> IsTrackInFavoritesAsync(int trackId)
        {
            return await _context.FavoriteTracks
                .AnyAsync(ft => ft.UserID == _currentUserId && ft.TrackID == trackId);
        }

        // Очистить все избранные треки
        public async Task<bool> ClearAllFavoritesAsync()
        {
            try
            {
                var favorites = _context.FavoriteTracks
                    .Where(ft => ft.UserID == _currentUserId);

                _context.FavoriteTracks.RemoveRange(favorites);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clearing favorites: {ex.Message}");
                return false;
            }
        }

        // Получить количество избранных треков
        public async Task<int> GetFavoritesCountAsync()
        {
            return await _context.FavoriteTracks.CountAsync(ft => ft.UserID == _currentUserId);


        }
    }
}
