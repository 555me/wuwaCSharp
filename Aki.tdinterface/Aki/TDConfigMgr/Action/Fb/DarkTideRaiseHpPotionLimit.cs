using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideRaiseHpPotionLimit : ActionParams
{
	private IDarkTideRaiseHpPotionLimit Instance;

	public virtual int RaiseValue => Instance.RaiseValue;

	public static DarkTideRaiseHpPotionLimit Create(IDarkTideRaiseHpPotionLimit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideRaiseHpPotionLimit
		{
			Instance = instance.Value
		};
	}
}
