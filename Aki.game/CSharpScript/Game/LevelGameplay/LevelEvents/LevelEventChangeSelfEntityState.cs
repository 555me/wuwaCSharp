using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventChangeSelfEntityState : LevelEventBase
{
	private int StateId;

	private int PbDataId;

	public LevelEventChangeSelfEntityState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ChangeSelfEntityState val = (ChangeSelfEntityState)(object)((inParams is ChangeSelfEntityState) ? inParams : null);
		int? num = null;
		num = GameplayTagUtils.GetTagIdByName(val.EntityState);
		int? num2 = null;
		EGeneralContextType? type = context.Type;
		if (type.HasValue)
		{
			switch (type.GetValueOrDefault())
			{
			default:
				return;
			case EGeneralContextType.Entity:
				num2 = (context as EntityContext).EntityId;
				break;
			case EGeneralContextType.Trigger:
				num2 = (context as TriggerContext).TriggerEntityId;
				break;
			}
			if (num.HasValue && num2.HasValue)
			{
				StateId = num.Value;
				EntityHandle entityById = CreatureModel.Instance.GetEntityById(num2.Value);
				PbDataId = CreatureModel.Instance.GetPbDataIdByEntity(entityById);
				CreateWaitEntityTask(PbDataId);
			}
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		LevelGeneralCommons.PrechangeStateTag(PbDataId, StateId, "LevelEventChangeSelfEntityState");
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		StateId = 0;
		PbDataId = 0;
	}
}
