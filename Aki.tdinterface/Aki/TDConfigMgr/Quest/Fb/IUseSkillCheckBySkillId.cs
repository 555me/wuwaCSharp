using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckBySkillId : IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBySkillId Instance;

	public override EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public virtual int SkillId => Instance.SkillId;

	public static IUseSkillCheckBySkillId Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckBySkillId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckBySkillId
		{
			Instance = instance.Value
		};
	}
}
