using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Proect_Numbero_1.Server
{
    public class PlaylistService
    {
        private readonly SQL_server _context;
        private readonly int _currentUserId;

        public PlaylistService(SQL_server context, int currentUserId)
        {
            _context = context;
            _currentUserId = currentUserId;
        }

        // Создать новый плейлист
        //PS Добавить пути попозжжж
        public async Task<Playlist> CreatePlaylistAsync(string playlistName, string imagePath = null)
        {
            var playlist = new Playlist
            {
                PlaylistName = playlistName,
                PlaylistImage = imagePath,
                UserID = _currentUserId,
                CreatedDate = DateTime.Now
            };

            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();
            return playlist;
        }

        // Добавить трек в плейлист
        public async Task<bool> AddTrackToPlaylistAsync(int playlistId, int trackId)
        {
            try
            {
                // Проверяем, не добавлен ли уже трек
                var exists = await _context.PlaylistTracks
                    .AnyAsync(pt => pt.PlaylistID == playlistId && pt.TrackID == trackId);

                if (exists)
                    return false;

                var playlistTrack = new PlaylistTrack
                {
                    PlaylistID = playlistId,
                    TrackID = trackId,
                    AddedDate = DateTime.Now
                };

                _context.PlaylistTracks.Add(playlistTrack);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding track to playlist: {ex.Message}");
                return false;
            }
        }

        // Получить все плейлисты пользователя
        public async Task<List<PlaylistDto>> GetUserPlaylistsAsync()
        {
            return await _context.Playlists
                .Where(p => p.UserID == _currentUserId)
                .Select(p => new PlaylistDto
                {
                    PlaylistID = p.PlaylistID,
                    PlaylistName = p.PlaylistName,
                    PlaylistImage = p.PlaylistImage,
                    CreatedDate = p.CreatedDate,
                    TrackCount = p.PlaylistTracks.Count
                })
                .ToListAsync();
        }

        // Получить треки плейлиста
        public async Task<List<PlaylistTrackDto>> GetPlaylistTracksAsync(int playlistId)
        {
            return await _context.PlaylistTracks
                .Where(pt => pt.PlaylistID == playlistId)
                .Include(pt => pt.Track)
                .OrderBy(pt => pt.AddedDate)
                .Select(pt => new PlaylistTrackDto
                {
                    PlaylistTrackID = pt.PlaylistTrackID,
                    TrackID = pt.TrackID,
                    Title = pt.Track.Title,
                    Artist = pt.Track.Artist,
                    Album = pt.Track.Album,
                    FilePath = pt.Track.FilePath,
                    AddedDate = pt.AddedDate
                })
                .ToListAsync();
        }

        // Удалить трек из плейлиста
        public async Task<bool> RemoveTrackFromPlaylistAsync(int playlistTrackId)
        {
            try
            {
                var playlistTrack = await _context.PlaylistTracks
                    .FindAsync(playlistTrackId);

                if (playlistTrack == null)
                    return false;

                _context.PlaylistTracks.Remove(playlistTrack);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing track from playlist: {ex.Message}");
                return false;
            }
        }

        // Удалить плейлист
        public async Task<bool> DeletePlaylistAsync(int playlistId)
        {
            try
            {
                var playlist = await _context.Playlists
                    .FirstOrDefaultAsync(p => p.PlaylistID == playlistId && p.UserID == _currentUserId);

                if (playlist == null)
                    return false;

                _context.Playlists.Remove(playlist);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting playlist: {ex.Message}");
                return false;
            }
        }
    }
}
