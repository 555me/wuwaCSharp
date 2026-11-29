using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDurationInteract
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDurationInteract Instance;

	public virtual float Duration => Instance.Duration;

	public static IDurationInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IDurationInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDurationInteract
		{
			Instance = instance.Value
		};
	}
}
