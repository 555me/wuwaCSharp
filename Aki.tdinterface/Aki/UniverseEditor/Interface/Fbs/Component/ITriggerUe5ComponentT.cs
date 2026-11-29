using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerUe5ComponentT
{
	public bool Disabled { get; set; }

	public int MaxTriggerTimes { get; set; }

	public bool IsNotLoad { get; set; }

	public ITriggerActionsT TriggerActions { get; set; }

	public byte NullMask { get; set; }

	public ITriggerUe5ComponentT()
	{
		Disabled = false;
		MaxTriggerTimes = 0;
		IsNotLoad = false;
		TriggerActions = null;
		NullMask = 0;
	}
}
