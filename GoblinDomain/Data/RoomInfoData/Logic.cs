namespace GoblinDomain.Data.RoomInfoData;

/// <summary>Plug-in class configuration for the application and presentation service layers.</summary>
public record Logic
{
	/// <summary>Gets or sets the file name of the application service plug-in library.</summary>
	public string AppServiceLibrary { get; init; } = string.Empty;

	/// <summary>Gets or sets the class name of the application service plug-in to instantiate.</summary>
	public string AppServiceClass { get; init; } = string.Empty;

	/// <summary>Gets or sets the file name of the presentation service plug-in library.</summary>
	public string PresentationServiceLibrary { get; init; } = string.Empty;

	/// <summary>Gets or sets the class name of the presentation service plug-in to instantiate.</summary>
	public string PresentationServiceClass { get; init; } = string.Empty;
}
