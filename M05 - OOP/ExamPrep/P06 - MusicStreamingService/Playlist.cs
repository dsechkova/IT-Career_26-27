using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class Playlist
{
    private string title;
    private List<Song> songs;

    public Playlist(string title)
    {
        this.Title = title;
        this.songs = new List<Song>();
    }

    public string Title
    {
        get { return this.title; }
        private set
        {
            if (value.Length < 3 || value.Length > 50)
            {
                throw new ArgumentException($"Playlist title should be between 3 and 50 characters!");
            }
            title = value;
        }
    }

    public void AddSong(Song song)
    {
        this.songs.Add(song);
    }

    public double TotalDuration()
    {
        double totalDuration = 0;
        foreach (var song in songs)
        {
            totalDuration += song.Duration;
        }
        return totalDuration;
    }

    public List<Song> GetSongsByArtist(string artist)
    {
        return songs
            .Where(x => x.Artist == artist)
            .OrderBy(x => x.Title)
            .ToList();
    }

    public List<Song> GetSongsByGenre(string genre)
    {
        return songs
            .Where(x => x.Genre == genre)
            .OrderBy(x => x.Title)
            .ToList();
    }
    public List<Song> GetSongsAboveDuration(int duration)
    {
        return songs
            .Where(x => x.Duration >= duration)
            .OrderByDescending(x => x.Duration)
            .ToList();
    }

    public override string ToString()
    {

        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Playlist: {Title}");
        sb.AppendLine($"Total Songs: {songs.Count}");
        return sb.ToString().TrimEnd();

    }
}

