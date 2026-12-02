using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class User
{
    private string username;
    private int age;
    private List<Playlist> playlists;

    public User(string username, int age)
    {
        this.Username = username;
        this.Age = age;
        this.playlists = new List<Playlist>();
    }

    public string Username
    {
        get { return this.username; }
        private set
        {
            if (value.Length < 3 || value.Length > 30)
            {
                throw new ArgumentException($"Username should be between 3 and 30 characters!");
            }
            username = value;
        }
    }

    public int Age
    {
        get { return this.age; }
        private set
        {
            if (value < 13)
            {
                throw new ArgumentException($"User must be at least 13 years old!");
            }
            age = value;
        }
    }

    public void AddPlaylist(Playlist playlist)
    {
        this.playlists.Add(playlist);
    }

    public Playlist GetPlaylist(string title)
    {
        return playlists.FirstOrDefault(p => p.Title == title);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Username: {this.Username}");
        sb.AppendLine($"Age: {this.Age}");
        sb.AppendLine($"Total Playlists: {this.playlists.Count}");
        return sb.ToString().TrimEnd();
    }
}

