using GoblinApplication.Base;

namespace GoblinApplication.LightingControl;

public class LightingItemInfoContainer(
	string id,
	string label,
	string icon,
	List<string> tags,
	int index)
	: InfoContainer(id, label, icon, tags)
{
	public int Index { get; init; } = index;
}
