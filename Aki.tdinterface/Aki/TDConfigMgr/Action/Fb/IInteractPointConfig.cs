using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractPointConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractPointConfig Instance;

	public virtual EInteractUnlockType Type => (EInteractUnlockType)Instance.Type;

	public static IInteractPointConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractPointConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPointConfig
		{
			Instance = instance.Value
		};
	}
}
