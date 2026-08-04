using System;

namespace LibSMTC
{
    /// <summary>
    /// Event payload for an OS-initiated shuffle state change request.
    /// </summary>
    public class ShuffleChangedRequestedEventArgs : EventArgs
    {
    /// <summary>
    /// Creates a new shuffle change request payload.
    /// </summary>
    /// <param name="shuffleEnabled">Requested shuffle state.</param>
    public ShuffleChangedRequestedEventArgs(bool shuffleEnabled)
    {
        ShuffleEnabled = shuffleEnabled;
    }

    /// <summary>
    /// Requested shuffle state.
    /// </summary>
    public bool ShuffleEnabled { get; }
    }
}