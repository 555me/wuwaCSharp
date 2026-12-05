using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggerMotorSkill : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggerMotorSkill Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int MotorSkillId => Instance.MotorSkillId;

	public static ITriggerMotorSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggerMotorSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerMotorSkill
		{
			Instance = instance.Value
		};
	}
}
