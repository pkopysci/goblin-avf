namespace GoblinUi.Utility
{
	/// <summary>
	/// Defines the transport control commands that can be sent to a device.
	/// </summary>
	public enum TransportTypes
	{
		/// <summary>The command type is unknown or unspecified.</summary>
		Unknown,
		/// <summary>Powers the device on.</summary>
		PowerOn,
		/// <summary>Powers the device off.</summary>
		PowerOff,
		/// <summary>Toggles the device power state.</summary>
		PowerToggle,
		/// <summary>Dials a channel number.</summary>
		Dial,
		/// <summary>Activates the dash or separator input during channel dialing.</summary>
		Dash,
		/// <summary>Increments the current channel by one.</summary>
		ChannelUp,
		/// <summary>Decrements the current channel by one.</summary>
		ChannelDown,
		/// <summary>Stops channel scanning or tuning.</summary>
		ChannelStop,
		/// <summary>Scrolls up one page in the current view.</summary>
		PageUp,
		/// <summary>Scrolls down one page in the current view.</summary>
		PageDown,
		/// <summary>Stops page scrolling.</summary>
		PageStop,
		/// <summary>Opens the program guide.</summary>
		Guide,
		/// <summary>Opens the main menu.</summary>
		Menu,
		/// <summary>Displays information about the current content.</summary>
		Info,
		/// <summary>Exits the current menu or screen.</summary>
		Exit,
		/// <summary>Navigates back to the previous screen.</summary>
		Back,
		/// <summary>Begins or resumes playback.</summary>
		Play,
		/// <summary>Pauses playback.</summary>
		Pause,
		/// <summary>Stops playback.</summary>
		Stop,
		/// <summary>Starts recording the current content.</summary>
		Record,
		/// <summary>Fast-forwards through content.</summary>
		ScanForward,
		/// <summary>Rewinds through content.</summary>
		ScanReverse,
		/// <summary>Skips forward to the next segment or chapter.</summary>
		SkipForward,
		/// <summary>Skips back to the previous segment or chapter.</summary>
		SkipReverse,
		/// <summary>Moves the cursor or focus upward.</summary>
		NavUp,
		/// <summary>Moves the cursor or focus downward.</summary>
		NavDown,
		/// <summary>Moves the cursor or focus to the left.</summary>
		NavLeft,
		/// <summary>Moves the cursor or focus to the right.</summary>
		NavRight,
		/// <summary>Stops navigation input.</summary>
		NavStop,
		/// <summary>Activates the red color button.</summary>
		Red,
		/// <summary>Activates the green color button.</summary>
		Green,
		/// <summary>Activates the yellow color button.</summary>
		Yellow,
		/// <summary>Activates the blue color button.</summary>
		Blue,
		/// <summary>Confirms or selects the currently focused item.</summary>
		Select,
		/// <summary>Returns to the previously viewed channel or content.</summary>
		Previous,
		/// <summary>Activates the DISH Network-specific function.</summary>
		DishNet,
		/// <summary>Replays the last few seconds of content.</summary>
		Replay,
		/// <summary>Ejects media from the device.</summary>
		Eject
	}
}