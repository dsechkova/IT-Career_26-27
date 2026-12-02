using System;
using System.Collections.Generic;
using System.Text;

public class AlbumSong : Song
{
    private string albumName;
    public AlbumSong(string title, int duration, string artist, string albumName, string genre)
        : base(title, duration, artist, genre)
    {
        this.AlbumName = albumName;
    }

    public string AlbumName
    {
        get { return this.albumName; }
        private set
        {
            if (value.Length < 3 || value.Length > 100)
            {
                throw new ArgumentException($"Album name should be between 3 and 100 characters!");
            }
            albumName = value;
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Album: {this.AlbumName}");
        return sb.ToString().TrimEnd();
    }
}

