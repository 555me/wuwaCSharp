using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFollowShooterSkillSkill : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterSkillSkill Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int SkillId => Instance.SkillId;

	public static IFollowShooterSkillSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterSkillSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterSkillSkill
		{
			Instance = instance.Value
		};
	}
}
