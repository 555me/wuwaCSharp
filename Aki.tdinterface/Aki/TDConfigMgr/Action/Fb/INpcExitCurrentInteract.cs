using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcExitCurrentInteract : INpcLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcExitCurrentInteract Instance;

	public override ENpcLeisureInteract Type => (ENpcLeisureInteract)Instance.Type;

	public override bool? KeepState
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepState;
		}
	}

	public static INpcExitCurrentInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcExitCurrentInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcExitCurrentInteract
		{
			Instance = instance.Value
		};
	}
}
