using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcLeisureInteractType Instance;

	public virtual ENpcLeisureInteract Type => (ENpcLeisureInteract)Instance.Type;

	public virtual bool? KeepState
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

	public static INpcLeisureInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcLeisureInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcLeisureInteractType
		{
			Instance = instance.Value
		};
	}
}
