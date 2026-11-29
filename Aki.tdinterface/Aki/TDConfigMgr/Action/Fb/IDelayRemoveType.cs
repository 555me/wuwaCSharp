using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDelayRemoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDelayRemoveType Instance;

	public virtual EDelayRemoveType Type => (EDelayRemoveType)Instance.Type;

	public static IDelayRemoveType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDelayRemoveType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDelayRemoveType
		{
			Instance = instance.Value
		};
	}
}
