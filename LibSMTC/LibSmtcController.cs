using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Windows.Media;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.Storage.Streams;

namespace LibSMTC
{

/// <summary>
/// Standalone System Media Transport Controls wrapper for desktop applications.
/// </summary>
public class LibSmtcController : IDisposable
{
    private readonly MediaPlayer _mediaPlayer;
    private readonly SystemMediaTransportControls _controls;
    private readonly SystemMediaTransportControlsDisplayUpdater _updater;
    private readonly SystemMediaTransportControlsTimelineProperties _timeline =
        new SystemMediaTransportControlsTimelineProperties();

    /// <summary>
    /// Creates and initializes a new SMTC session.
    /// </summary>
    public LibSmtcController()
    {
        _mediaPlayer = new MediaPlayer();
        _mediaPlayer.CommandManager.IsEnabled = false;

        _controls = _mediaPlayer.SystemMediaTransportControls;
        _updater = _controls.DisplayUpdater;

        _controls.IsEnabled = true;
        SetButtons(new SmtcButtonOptions());

        _controls.ButtonPressed += Controls_ButtonPressed;
        _controls.PlaybackPositionChangeRequested += Controls_PlaybackPositionChangeRequested;
        _controls.ShuffleEnabledChangeRequested += Controls_ShuffleEnabledChangeRequested;
        _controls.AutoRepeatModeChangeRequested += Controls_AutoRepeatModeChangeRequested;
    }

    /// <summary>
    /// Gets or sets whether the OS media controls are enabled.
    /// </summary>
    public bool IsEnabled
    {
        get => _controls.IsEnabled;
        set => _controls.IsEnabled = value;
    }

    /// <summary>
    /// Gets or sets the playback status presented to the OS.
    /// </summary>
    public MediaPlaybackStatus PlaybackStatus
    {
        get => _controls.PlaybackStatus;
        set
        {
            _controls.IsEnabled = value != MediaPlaybackStatus.Closed;
            _controls.PlaybackStatus = value;
        }
    }

    /// <summary>
    /// Gets or sets the current shuffle state.
    /// </summary>
    public bool IsShuffleActive
    {
        get => _controls.ShuffleEnabled;
        set => _controls.ShuffleEnabled = value;
    }

    /// <summary>
    /// Gets or sets the current repeat mode.
    /// </summary>
    public MediaPlaybackAutoRepeatMode RepeatMode
    {
        get => _controls.AutoRepeatMode;
        set => _controls.AutoRepeatMode = value;
    }

    /// <summary>
    /// Raised when the OS requests playback to start.
    /// </summary>
    public event EventHandler PlayRequested;

    /// <summary>
    /// Raised when the OS requests playback to pause.
    /// </summary>
    public event EventHandler PauseRequested;

    /// <summary>
    /// Raised when the OS requests playback to stop.
    /// </summary>
    public event EventHandler StopRequested;

    /// <summary>
    /// Raised when the OS requests moving to the next item.
    /// </summary>
    public event EventHandler NextRequested;

    /// <summary>
    /// Raised when the OS requests moving to the previous item.
    /// </summary>
    public event EventHandler PreviousRequested;

    /// <summary>
    /// Raised when the OS requests fast-forward.
    /// </summary>
    public event EventHandler FastForwardRequested;

    /// <summary>
    /// Raised when the OS requests rewind.
    /// </summary>
    public event EventHandler RewindRequested;

    /// <summary>
    /// Raised when the OS requests a new playback position.
    /// </summary>
    public event EventHandler<SeekRequestedEventArgs> SeekRequested;

    /// <summary>
    /// Raised when the OS requests a shuffle state change.
    /// </summary>
    public event EventHandler<ShuffleChangedRequestedEventArgs> ShuffleChangeRequested;

    /// <summary>
    /// Raised when the OS requests a repeat mode change.
    /// </summary>
    public event EventHandler<RepeatModeChangedRequestedEventArgs> RepeatModeChangeRequested;

    /// <summary>
    /// Updates playback state to Playing.
    /// </summary>
    public void Play() => PlaybackStatus = MediaPlaybackStatus.Playing;

    /// <summary>
    /// Updates playback state to Paused.
    /// </summary>
    public void Pause() => PlaybackStatus = MediaPlaybackStatus.Paused;

    /// <summary>
    /// Clears current metadata and updates playback state to Stopped.
    /// </summary>
    public void Stop()
    {
        _updater.ClearAll();
        PlaybackStatus = MediaPlaybackStatus.Stopped;
    }

    /// <summary>
    /// Updates playback state to Closed.
    /// </summary>
    public void Close() => PlaybackStatus = MediaPlaybackStatus.Closed;

    /// <summary>
    /// Enables or disables specific transport control buttons.
    /// </summary>
    /// <param name="options">Button state options to apply.</param>
    public void SetButtons(SmtcButtonOptions options)
    {
        _controls.IsPlayEnabled = options.PlayEnabled;
        _controls.IsPauseEnabled = options.PauseEnabled;
        _controls.IsStopEnabled = options.StopEnabled;
        _controls.IsNextEnabled = options.NextEnabled;
        _controls.IsPreviousEnabled = options.PreviousEnabled;
        _controls.IsFastForwardEnabled = options.FastForwardEnabled;
        _controls.IsRewindEnabled = options.RewindEnabled;
    }

    /// <summary>
    /// Updates metadata shown by the OS media overlay.
    /// </summary>
    /// <param name="metadata">Metadata object to publish.</param>
    public void SetMetadata(SmtcMetadata metadata)
    {
        _updater.ClearAll();
        _updater.Type = metadata.Type;

        if (metadata.Type == MediaPlaybackType.Music)
        {
            var music = _updater.MusicProperties;
            music.Title = metadata.Title;
            music.Artist = metadata.Artist;
            music.AlbumTitle = metadata.AlbumTitle;
            music.AlbumArtist = metadata.AlbumArtist;

            if (metadata.TrackNumber > 0)
            {
                music.TrackNumber = (uint)metadata.TrackNumber;
            }

            if (metadata.AlbumTrackCount > 0)
            {
                music.AlbumTrackCount = (uint)metadata.AlbumTrackCount;
            }

            ApplyGenres(music.Genres, metadata.Genres);
        }
        else if (metadata.Type == MediaPlaybackType.Video)
        {
            var video = _updater.VideoProperties;
            video.Title = metadata.Title;
            video.Subtitle = metadata.Subtitle;
            ApplyGenres(video.Genres, metadata.Genres);
        }
        else if (metadata.Type == MediaPlaybackType.Image)
        {
            _updater.ImageProperties.Title = metadata.Title;
            _updater.ImageProperties.Subtitle = metadata.Subtitle;
        }

        _updater.Update();
    }

    /// <summary>
    /// Convenience method for setting music metadata.
    /// </summary>
    public void SetMusicMetadata(
        string title,
        string artist,
        string albumTitle = "",
        string albumArtist = "",
        int trackNumber = 0,
        int albumTrackCount = 0,
        string[] genres = null)
    {
        SetMetadata(new SmtcMetadata
        {
            Type = MediaPlaybackType.Music,
            Title = title,
            Artist = artist,
            AlbumTitle = albumTitle,
            AlbumArtist = albumArtist,
            TrackNumber = trackNumber,
            AlbumTrackCount = albumTrackCount,
            Genres = genres
        });
    }

    /// <summary>
    /// Sets artwork from a local file path.
    /// </summary>
    /// <param name="filePath">Absolute path to an image file.</param>
    public async Task SetThumbnailFromFileAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return;
        }

        var file = await StorageFile.GetFileFromPathAsync(filePath);
        _updater.Thumbnail = RandomAccessStreamReference.CreateFromFile(file);
        _updater.Update();
    }

    /// <summary>
    /// Sets artwork from a URI.
    /// </summary>
    /// <param name="uri">URI to an image resource.</param>
    public void SetThumbnailFromUri(Uri uri)
    {
        _updater.Thumbnail = RandomAccessStreamReference.CreateFromUri(uri);
        _updater.Update();
    }

    /// <summary>
    /// Sets artwork from in-memory image bytes.
    /// </summary>
    /// <param name="imageData">Raw image data bytes.</param>
    public async Task SetThumbnailFromBytesAsync(byte[] imageData)
    {
        if (imageData.Length == 0)
        {
            return;
        }

        using (var stream = new InMemoryRandomAccessStream())
        {
            using (var writer = new DataWriter(stream))
            {
                writer.WriteBytes(imageData);
                await writer.StoreAsync();
                await writer.FlushAsync();
                writer.DetachStream();
            }

            stream.Seek(0);
            _updater.Thumbnail = RandomAccessStreamReference.CreateFromStream(stream);
            _updater.Update();
        }
    }

    /// <summary>
    /// Sets artwork from a readable stream.
    /// </summary>
    /// <param name="stream">Input stream containing image data.</param>
    public async Task SetThumbnailFromStreamAsync(Stream stream)
    {
        using (var ms = new MemoryStream())
        {
            await stream.CopyToAsync(ms);
            await SetThumbnailFromBytesAsync(ms.ToArray());
        }
    }

    /// <summary>
    /// Clears currently displayed artwork.
    /// </summary>
    public void ClearThumbnail()
    {
        _updater.Thumbnail = null;
        _updater.Update();
    }

    /// <summary>
    /// Updates timeline information shown by the OS.
    /// </summary>
    /// <param name="timeline">Timeline values to publish.</param>
    public void SetTimeline(SmtcTimelineInfo timeline)
    {
        var end = timeline.End == TimeSpan.Zero ? timeline.Duration : timeline.End;

        _timeline.StartTime = timeline.Start;
        _timeline.MinSeekTime = timeline.Start;
        _timeline.Position = timeline.Position;
        _timeline.MaxSeekTime = end;
        _timeline.EndTime = timeline.Duration;

        _controls.UpdateTimelineProperties(_timeline);
    }

    /// <summary>
    /// Updates timeline information using position and duration.
    /// </summary>
    /// <param name="position">Current playback position.</param>
    /// <param name="duration">Total duration of the current media item.</param>
    public void SetTimeline(TimeSpan position, TimeSpan duration)
    {
        SetTimeline(new SmtcTimelineInfo
        {
            Position = position,
            Duration = duration,
            Start = TimeSpan.Zero,
            End = duration
        });
    }

    /// <summary>
    /// Clears metadata and timeline presentation.
    /// </summary>
    public void Clear()
    {
        _updater.ClearAll();
    }

    /// <summary>
    /// Unhooks event handlers and disposes underlying resources.
    /// </summary>
    public void Dispose()
    {
        _controls.ButtonPressed -= Controls_ButtonPressed;
        _controls.PlaybackPositionChangeRequested -= Controls_PlaybackPositionChangeRequested;
        _controls.ShuffleEnabledChangeRequested -= Controls_ShuffleEnabledChangeRequested;
        _controls.AutoRepeatModeChangeRequested -= Controls_AutoRepeatModeChangeRequested;

        _updater.ClearAll();
        _mediaPlayer.Dispose();
    }

    private static void ApplyGenres(IList<string> target, IEnumerable<string> genres)
    {
        target.Clear();
        if (genres == null)
        {
            return;
        }

        foreach (var genre in genres)
        {
            target.Add(genre);
        }
    }

    private void Controls_ButtonPressed(SystemMediaTransportControls sender, SystemMediaTransportControlsButtonPressedEventArgs args)
    {
        switch (args.Button)
        {
            case SystemMediaTransportControlsButton.Play:
                PlayRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.Pause:
                PauseRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.Stop:
                StopRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.Next:
                NextRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.Previous:
                PreviousRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.FastForward:
                FastForwardRequested?.Invoke(this, EventArgs.Empty);
                break;
            case SystemMediaTransportControlsButton.Rewind:
                RewindRequested?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    private void Controls_PlaybackPositionChangeRequested(SystemMediaTransportControls sender, PlaybackPositionChangeRequestedEventArgs args)
    {
        SeekRequested?.Invoke(this, new SeekRequestedEventArgs(args.RequestedPlaybackPosition));
    }

    private void Controls_ShuffleEnabledChangeRequested(SystemMediaTransportControls sender, ShuffleEnabledChangeRequestedEventArgs args)
    {
        ShuffleChangeRequested?.Invoke(this, new ShuffleChangedRequestedEventArgs(args.RequestedShuffleEnabled));
    }

    private void Controls_AutoRepeatModeChangeRequested(SystemMediaTransportControls sender, AutoRepeatModeChangeRequestedEventArgs args)
    {
        RepeatModeChangeRequested?.Invoke(this, new RepeatModeChangedRequestedEventArgs(args.RequestedAutoRepeatMode));
    }
}
}