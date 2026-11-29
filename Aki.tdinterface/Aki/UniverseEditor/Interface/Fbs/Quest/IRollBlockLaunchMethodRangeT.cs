namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRollBlockLaunchMethodRangeT
{
	public ERollBlockLaunchMethod Type { get; set; }

	public int TargetId { get; set; }

	public IRollBlockLaunchMethodRangeT()
	{
		Type = ERollBlockLaunchMethod.Interact;
		TargetId = 0;
	}
}
