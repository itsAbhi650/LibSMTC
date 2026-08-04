using System;
using Windows.Media;

namespace LibSMTC
{
    /// <summary>
    /// Event payload for an OS-initiated repeat mode change request.
    /// </summary>
    public class RepeatModeChangedRequestedEventArgs : EventArgs
    {
    /// <summary>
    /// Creates a new repeat mode request payload.
    /// </summary>
    /// <param name="repeatMode">Requested repeat mode.</param>
    public RepeatModeChangedRequestedEventArgs(MediaPlaybackAutoRepeatMode repeatMode)
    {
        RepeatMode = repeatMode;
    }

    /// <summary>
    /// Requested repeat mode.
    /// </summary>
    public MediaPlaybackAutoRepeatMode RepeatMode { get; }
    }
}