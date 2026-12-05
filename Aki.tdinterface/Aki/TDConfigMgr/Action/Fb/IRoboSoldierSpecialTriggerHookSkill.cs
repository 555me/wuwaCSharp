using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoboSoldierSpecialTriggerHookSkill : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoboSoldierSpecialTriggerHookSkill Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int HookEntityId => Instance.HookEntityId;

	public static IRoboSoldierSpecialTriggerHookSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoboSoldierSpecialTriggerHookSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoboSoldierSpecialTriggerHookSkill
		{
			Instance = instance.Value
		};
	}
}
