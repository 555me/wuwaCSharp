namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRollBlockStartupMethodBaseT
{
	public ERollBlockLaunchMethod Type { get; set; }

	public IRollBlockStartupMethodBaseT()
	{
		Type = ERollBlockLaunchMethod.Interact;
	}
}
