using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Linq;

public class Controller
{
    private Dictionary<string, User> users;
    public Controller()
    {
        this.users = new Dictionary<string, User>();
    }
    public string AddUser(List<string> args)
    {
        string username = args[0];
        int age = int.Parse(args[1]);
        User user = new User(username, age);
        users.Add(username, user);
        return $"Created User {username}!";
    }
    public string AddPlaylist(List<string> args)
    {
        string username = args[0];
        string title = args[1];
        Playlist playlist = new Playlist(title);
        users[username].AddPlaylist(playlist);
        return $"Created Playlist {title} for User {username}!";
    }
    public string AddSongToPlaylist(List<string> args)
    {
        string username = args[0];
        string playlistTitle = args[1];
        string songTitle = args[2];
        int duration = int.Parse(args[3]);
        string artist = args[4];
        string genre = args[5];
        string type = args[6];

        Song song = null;

        if (type.ToLower() == "single")
        {
            song = new Single(songTitle, duration, artist, args[7], genre);
        }
        else if (type.ToLower() == "albumsong")
        {
            string albumName = args[7];
            song = new AlbumSong(songTitle, duration, artist, albumName, genre);
        }

        users[username].GetPlaylist(playlistTitle).AddSong(song);
        return $"Added song {songTitle} to Playlist {playlistTitle}!";
    }
    public string GetTotalDurationOfPlaylist(List<string> args)
    {
        string username = args[0];
        string playlistTitle = args[1];
        double duration = users[username].GetPlaylist(playlistTitle).TotalDuration();
        return $"Total duration of {playlistTitle}: {duration} seconds";
    }
    public string GetSongsByArtistFromPlaylist(List<string> args)
    {
        string username = args[0];
        string playlistTitle = args[1];
        List<Song> songs = users[username].GetPlaylist(playlistTitle).GetSongsByArtist(args[2]);
        return string.Join(Environment.NewLine, songs.Select(s => s.ToString()));
    }
    public string GetSongsByGenreFromPlaylist(List<string> args)
    {
        string username = args[0];
        string playlistTitle = args[1];
        List<Song> songs = users[username].GetPlaylist(playlistTitle).GetSongsByGenre(args[2]);
        return string.Join(Environment.NewLine, songs.Select(s => s.ToString()));
    }
    public string GetSongsAboveDurationFromPlaylist(List<string> args)
    {
        string username = args[0];
        string playlistTitle = args[1];
        int duration = int.Parse(args[2]);
        List<Song> songs = users[username].GetPlaylist(playlistTitle).GetSongsAboveDuration(duration);
        return string.Join(Environment.NewLine, songs.Select(s => s.ToString()));
    }

}

