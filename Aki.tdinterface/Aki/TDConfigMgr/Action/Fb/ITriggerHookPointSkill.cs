using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggerHookPointSkill : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggerHookPointSkill Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int? AssistCharacterId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.AssistCharacterId;
		}
	}

	public virtual int HookEntityId => Instance.HookEntityId;

	public virtual EHookTriggerType? SpecTriggerType
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EHookTriggerType)Instance.SpecTriggerType;
		}
	}

	public static ITriggerHookPointSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggerHookPointSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerHookPointSkill
		{
			Instance = instance.Value
		};
	}
}
