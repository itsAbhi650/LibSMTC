using System;

namespace LibSMTC
{
    /// <summary>
    /// Timeline state sent to System Media Transport Controls.
    /// </summary>
    public class SmtcTimelineInfo
    {
    /// <summary>
    /// Current playback position.
    /// </summary>
    public TimeSpan Position { get; set; }

    /// <summary>
    /// Total duration of the media item.
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Minimum seekable position.
    /// </summary>
    public TimeSpan Start { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Maximum seekable position.
    /// </summary>
    public TimeSpan End { get; set; } = TimeSpan.Zero;
    }
}