using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckByFollowShooterSkillId : IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByFollowShooterSkillId Instance;

	public override EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public virtual int SkillId => Instance.SkillId;

	public static IUseSkillCheckByFollowShooterSkillId Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByFollowShooterSkillId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckByFollowShooterSkillId
		{
			Instance = instance.Value
		};
	}
}
