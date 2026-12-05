using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkEffectActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectActionType Instance;

	public virtual ETalkEffectActionType Type => (ETalkEffectActionType)Instance.Type;

	public static ITalkEffectActionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectActionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkEffectActionType
		{
			Instance = instance.Value
		};
	}
}
