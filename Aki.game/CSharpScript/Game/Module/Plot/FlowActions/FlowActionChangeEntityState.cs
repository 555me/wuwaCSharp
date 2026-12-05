using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeEntityState : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I4, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		ChangeEntityState val2 = (ChangeEntityState)(object)((val is ChangeEntityState) ? val : null);
		int? id = null;
		List<int> entityIds = new List<int>();
		EChangeEntityState type = val2.Type;
		switch ((int)type)
		{
		case 0:
		{
			id = GameplayTagUtils.GetTagIdByName(((IChangeEntityStateDirectly)val2).State);
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = val2.EntityId;
			entityIds = list;
			break;
		}
		case 1:
			id = GameplayTagUtils.GetTagIdByName(((IChangeEntityStateBatchDirectly)val2).State);
			entityIds = ((IChangeEntityStateBatchDirectly)val2).EntityIds;
			break;
		case 2:
			FlowController.Instance.LogError("不支持的切换实体状态", default(ReadOnlySpan<(string, object)>));
			break;
		}
		if (id.HasValue)
		{
			WaitEntityTask.CreateWithPbDataId("FlowActionChangeEntityState.OnExecute", entityIds, (bool? result) =>
			{
				foreach (int item in entityIds)
				{
					EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
					if (entityByPbDataId != null && entityByPbDataId.IsInit)
					{
						LevelGeneralCommons.PrechangeStateTag(item, id.Value, "ShowInPlotSequence");
					}
				}
				FinishExecute(isSuccess: true);
			});
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}
}
