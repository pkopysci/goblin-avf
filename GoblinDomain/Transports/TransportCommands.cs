namespace GoblinDomain.Transports;

/// <summary>
/// Generic transport commands used for DVD players, Blu-ray players, and TV Tuners.
/// </summary>
public enum TransportCommands
{
	/// <summary>Skips to the previous chapter or track.</summary>
	ReverseSkip,
	/// <summary>Scans backwards through content.</summary>
	ReverseScan,
	/// <summary>Skips to the next chapter or track.</summary>
	ForwardSkip,
	/// <summary>Scans forward through content.</summary>
	ForwardScan,
	/// <summary>Begins playback.</summary>
	Play,
	/// <summary>Pauses playback.</summary>
	Pause,
	/// <summary>Stops playback.</summary>
	Stop,
	/// <summary>Starts recording.</summary>
	Record,
	/// <summary>Toggles between play and pause.</summary>
	PlayPause,
	/// <summary>Toggles device power on or off.</summary>
	PowerToggle,
	/// <summary>Powers the device on.</summary>
	PowerOn,
	/// <summary>Powers the device off.</summary>
	PowerOff,
	/// <summary>Sends the red color button command.</summary>
	Red,
	/// <summary>Sends the green color button command.</summary>
	Green,
	/// <summary>Sends the yellow color button command.</summary>
	Yellow,
	/// <summary>Sends the blue color button command.</summary>
	Blue,
	/// <summary>Increments the channel by one.</summary>
	ChannelUp,
	/// <summary>Decrements the channel by one.</summary>
	ChannelDown,
	/// <summary>Sends the digit 0 for direct channel entry.</summary>
	Chan0,
	/// <summary>Sends the digit 1 for direct channel entry.</summary>
	Chan1,
	/// <summary>Sends the digit 2 for direct channel entry.</summary>
	Chan2,
	/// <summary>Sends the digit 3 for direct channel entry.</summary>
	Chan3,
	/// <summary>Sends the digit 4 for direct channel entry.</summary>
	Chan4,
	/// <summary>Sends the digit 5 for direct channel entry.</summary>
	Chan5,
	/// <summary>Sends the digit 6 for direct channel entry.</summary>
	Chan6,
	/// <summary>Sends the digit 7 for direct channel entry.</summary>
	Chan7,
	/// <summary>Sends the digit 8 for direct channel entry.</summary>
	Chan8,
	/// <summary>Sends the digit 9 for direct channel entry.</summary>
	Chan9,
	/// <summary>Opens the home menu.</summary>
	HomeMenu,
	/// <summary>Opens the top-level disc menu.</summary>
	TopMenu,
	/// <summary>Opens the program guide.</summary>
	Guide,
	/// <summary>Confirms a selection.</summary>
	Enter,
	/// <summary>Exits the current menu or context.</summary>
	Exit,
	/// <summary>Moves the cursor or selection up.</summary>
	Up,
	/// <summary>Moves the cursor or selection down.</summary>
	Down,
	/// <summary>Moves the cursor or selection left.</summary>
	Left,
	/// <summary>Moves the cursor or selection right.</summary>
	Right,
}
