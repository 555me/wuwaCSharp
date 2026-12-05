using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBase Instance;

	public virtual EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public static IUseSkillCheckBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckBase
		{
			Instance = instance.Value
		};
	}
}
