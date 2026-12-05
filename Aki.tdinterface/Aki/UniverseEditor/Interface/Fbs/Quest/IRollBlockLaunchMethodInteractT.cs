namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRollBlockLaunchMethodInteractT
{
	public ERollBlockLaunchMethod Type { get; set; }

	public int TargetId { get; set; }

	public IRollBlockLaunchMethodInteractT()
	{
		Type = ERollBlockLaunchMethod.Interact;
		TargetId = 0;
	}
}
