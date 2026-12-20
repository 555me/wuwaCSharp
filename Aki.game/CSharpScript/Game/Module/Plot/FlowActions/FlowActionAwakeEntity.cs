using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionAwakeEntity : FlowActionServerAction
{
	public WaitEntityTask? Task;

	private List<int>? AwakeEntityIds;

	protected override void OnExecute()
	{
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			FinishExecute(isSuccess: true);
			return;
		}
		if (ActionInfo.Params == null)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		ActionParams val = ActionInfo.Params;
		AwakeEntity val2 = (AwakeEntity)(object)((val is AwakeEntity) ? val : null);
		if (((val2 != null) ? val2.EntityIds : null) == null || val2.EntityIds.Count == 0)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		bool flag = false;
		List<int> list = new List<int>();
		foreach (int entityId in val2.EntityIds)
		{
			if (FlowActionUtils.CheckEntityInAoi(entityId) == false)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("pbDataId", entityId);
				buffer[1] = ("flow", Context.FormatId);
				buffer[2] = ("id", ActionInfo.ActionId);
				instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情中唤醒实体过远，请检查配置", (ReadOnlySpan<(string, object)>)buffer);
				flag = true;
			}
			else
			{
				list.Add(entityId);
			}
		}
		if (flag)
		{
			RequestServerAction();
			if (list.Count == 0)
			{
				FinishExecute(isSuccess: true);
			}
			else
			{
				AwakeEntity(list);
			}
		}
		else
		{
			AwakeEntity(val2.EntityIds);
		}
	}

	private void AwakeEntity(List<int> entityIds)
	{
		if (entityIds.Count == 0)
		{
			return;
		}
		foreach (int entityId in entityIds)
		{
			CreatureController.Instance.RecoverDensityEntity(entityId, "Plot");
		}
		AwakeEntityIds = entityIds;
		Task = WaitEntityTask.CreateWithPbDataId("FlowActionAwakeEntity.OnExecute", entityIds, OnEntityReady, 20000, checkExist: false);
	}

	private void OnEntityReady(bool? result)
	{
		Task = null;
		if (result != true)
		{
			FlowController.Instance.LogError("加载实体失败", default(ReadOnlySpan<(string, object)>));
		}
		if (AwakeEntityIds != null)
		{
			List<int> list = new List<int>();
			foreach (int awakeEntityId in AwakeEntityIds)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(awakeEntityId);
				if (entityByPbDataId == null)
				{
					list.Add(awakeEntityId);
				}
				else
				{
					CreatureController.Instance.SetEntityEnable((Entity?)(object)entityByPbDataId.Entity, enable: true, "FlowActionAwakeEntity.OnEntityReady");
				}
			}
			if (list.Count > 0)
			{
				FlowController.Instance.LogError("AwakeEntity失败的实体列表", ("pbDataIds", (object)list));
			}
		}
		AwakeEntityIds = null;
		RecordAction();
		FinishExecute(isSuccess: true);
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}

	protected override void OnInterruptExecute()
	{
		Task?.Cancel();
		Task = null;
		AwakeEntityIds = null;
		FinishExecute(isSuccess: true);
	}

	protected override void OnRollback(ActionRecord actionRecord, FlowContext context)
	{
		ActionParams val = actionRecord.ActionInfo.Params;
		foreach (int entityId in ((AwakeEntity)((val is AwakeEntity) ? val : null)).EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId != null && entityByPbDataId.IsInit)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entityByPbDataId.Entity, enable: false, "FlowActionAwakeEntity.OnRollback");
			}
		}
	}
}
