using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISkillBtnEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISkillBtnEffectBase Instance;

	public virtual ESkillBtnEffectType Type => (ESkillBtnEffectType)Instance.Type;

	public static ISkillBtnEffectBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISkillBtnEffectBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkillBtnEffectBase
		{
			Instance = instance.Value
		};
	}
}
