using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowChangeEntityState : LevelFlowActionBase
{
	private ChangeEntityState? Params;

	private int StateId;

	private List<int>? EntityIds;

	public LevelFlowChangeEntityState Init(ChangeEntityState param)
	{
		Params = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		ChangeEntityState val = Params;
		switch ((val != null) ? new Nullable(val.Type) : ((Nullable)null))
		{
		case (EChangeEntityState)0L:
		{
			StateId = GameplayTagUtils.GetTagIdByName(((IChangeEntityStateDirectly)((val is IChangeEntityStateDirectly) ? val : null)).State);
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = val.EntityId;
			EntityIds = list;
			break;
		}
		case (EChangeEntityState)1L:
		{
			StateId = GameplayTagUtils.GetTagIdByName(((IChangeEntityStateBatchDirectly)((val is IChangeEntityStateBatchDirectly) ? val : null)).State);
			ChangeEntityState obj = ((val is IChangeEntityStateBatchDirectly) ? val : null);
			EntityIds = ((obj != null) ? ((IChangeEntityStateBatchDirectly)obj).EntityIds : null);
			break;
		}
		case (EChangeEntityState)2L:
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "不支持的切换实体状态", default(ReadOnlySpan<(string, object)>));
			break;
		}
		if (EntityIds != null)
		{
			CreateWaitEntityTask(OneOf<List<int>, int>.op_Implicit(EntityIds));
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		foreach (int entityId in EntityIds)
		{
			LevelGeneralCommons.PrechangeStateTag(entityId, StateId, "ShowInRefSequence");
		}
		FinishExecute(isSuccess: true);
	}
}
