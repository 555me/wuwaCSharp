using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectType Instance;

	public virtual ETalkEffectType Type => (ETalkEffectType)Instance.Type;

	public static ITalkEffectType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkEffectType
		{
			Instance = instance.Value
		};
	}
}
