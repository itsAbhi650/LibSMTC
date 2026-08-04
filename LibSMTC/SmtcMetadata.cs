using System;
using Windows.Media;

namespace LibSMTC
{
    /// <summary>
    /// Metadata model sent from the player to System Media Transport Controls.
    /// </summary>
    public class SmtcMetadata
    {
    /// <summary>
    /// Media type associated with the metadata payload.
    /// </summary>
    public MediaPlaybackType Type { get; set; } = MediaPlaybackType.Music;

    // Common
    /// <summary>
    /// Media title shown by the OS.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    // Music
    /// <summary>
    /// Primary artist name for music media.
    /// </summary>
    public string Artist { get; set; } = string.Empty;

    /// <summary>
    /// Album title for music media.
    /// </summary>
    public string AlbumTitle { get; set; } = string.Empty;

    /// <summary>
    /// Album artist for music media.
    /// </summary>
    public string AlbumArtist { get; set; } = string.Empty;

    /// <summary>
    /// Track number within the album.
    /// </summary>
    public int TrackNumber { get; set; }

    /// <summary>
    /// Total number of tracks in the album.
    /// </summary>
    public int AlbumTrackCount { get; set; }

    // Video/Image
    /// <summary>
    /// Subtitle field for video or image media.
    /// </summary>
    public string Subtitle { get; set; } = string.Empty;

    // Music/Video
    /// <summary>
    /// Optional list of genres.
    /// </summary>
    public string[] Genres { get; set; }
    }
}