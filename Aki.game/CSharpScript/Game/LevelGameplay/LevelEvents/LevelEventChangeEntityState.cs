using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventChangeEntityState : LevelEventBase
{
	private ChangeEntityState? Config;

	private int StateId;

	private List<int>? EntityIds;

	public LevelEventChangeEntityState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		if ((context.Type != EGeneralContextType.Entity || !(context as EntityContext).ClientExecuteActions) && (context.Type != EGeneralContextType.Trigger || !(context as TriggerContext).IsClientTrigger))
		{
			FinishExecute(value: true);
			return;
		}
		Config = (ChangeEntityState?)(object)((inParams is ChangeEntityState) ? inParams : null);
		int? num = null;
		EChangeEntityState type = Config.Type;
		switch ((int)type)
		{
		case 0:
		{
			ChangeEntityState? config2 = Config;
			num = GameplayTagUtils.GetTagIdByName(((IChangeEntityStateDirectly)((config2 is IChangeEntityStateDirectly) ? config2 : null)).State);
			EntityIds = new List<int> { Config.EntityId };
			break;
		}
		case 2:
			Log.Instance.Error((ELogModule)119, (ELogAuthor)27, "不支持的切换实体状态", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
			return;
		case 1:
		{
			ChangeEntityState? config = Config;
			IChangeEntityStateBatchDirectly val = (IChangeEntityStateBatchDirectly)(object)((config is IChangeEntityStateBatchDirectly) ? config : null);
			num = GameplayTagUtils.GetTagIdByName(val.State);
			EntityIds = val.EntityIds;
			break;
		}
		}
		if (!num.HasValue)
		{
			FinishExecute(value: true);
			return;
		}
		StateId = num.Value;
		CreateWaitEntityTask(EntityIds);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		foreach (int entityId in EntityIds)
		{
			LevelGeneralCommons.PrechangeStateTag(entityId, StateId, "ShowInRefSequence");
		}
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		Config = null;
		StateId = 0;
		EntityIds = null;
	}
}
