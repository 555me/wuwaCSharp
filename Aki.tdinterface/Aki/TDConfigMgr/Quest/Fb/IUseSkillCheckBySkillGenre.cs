using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckBySkillGenre : IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBySkillGenre Instance;

	public override EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public virtual ESkillCategory SkillGenre => (ESkillCategory)Instance.SkillGenre;

	public static IUseSkillCheckBySkillGenre Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBySkillGenre? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckBySkillGenre
		{
			Instance = instance.Value
		};
	}
}
