namespace LibSMTC
{
    /// <summary>
    /// Per-button enablement options for System Media Transport Controls.
    /// </summary>
    public class SmtcButtonOptions
    {
    /// <summary>
    /// Enables the Play command.
    /// </summary>
    public bool PlayEnabled { get; set; } = true;

    /// <summary>
    /// Enables the Pause command.
    /// </summary>
    public bool PauseEnabled { get; set; } = true;

    /// <summary>
    /// Enables the Stop command.
    /// </summary>
    public bool StopEnabled { get; set; } = true;

    /// <summary>
    /// Enables the Next command.
    /// </summary>
    public bool NextEnabled { get; set; } = true;

    /// <summary>
    /// Enables the Previous command.
    /// </summary>
    public bool PreviousEnabled { get; set; } = true;

    /// <summary>
    /// Enables the Fast Forward command.
    /// </summary>
    public bool FastForwardEnabled { get; set; }

    /// <summary>
    /// Enables the Rewind command.
    /// </summary>
    public bool RewindEnabled { get; set; }
    }
}