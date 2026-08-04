using System;

namespace LibSMTC
{
    /// <summary>
    /// Event payload for an OS-initiated seek request.
    /// </summary>
    public class SeekRequestedEventArgs : EventArgs
    {
    /// <summary>
    /// Creates a new seek request payload.
    /// </summary>
    /// <param name="position">Requested playback position.</param>
    public SeekRequestedEventArgs(TimeSpan position)
    {
        Position = position;
    }

    /// <summary>
    /// Requested playback position.
    /// </summary>
    public TimeSpan Position { get; }
    }
}