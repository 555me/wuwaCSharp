using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowSetClientEntityVisible : LevelFlowActionBase
{
	private SetEntityClientVisible? Param;

	public LevelFlowSetClientEntityVisible Init(SetEntityClientVisible param)
	{
		Param = param;
		return this;
	}

	protected override void OnExecute()
	{
		SetEntityClientVisible param = Param;
		if (param == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		if (param.EntityIds == null || param.EntityIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "目标Entity未配置", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		foreach (int entityId in param.EntityIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(entityId)?.Entity;
			if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
			{
				Log.Instance.Warn((ELogModule)122, (ELogAuthor)32, "目标Entity不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)entityId)));
			}
			else
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, param.Visible, "LevelEventSetClientEntityVisible", sync: true);
			}
		}
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		ref(string, object) reference = ref buffer[2];
		SetEntityClientVisible? param = Param;
		reference = ("EntityIds", (((param != null) ? param.EntityIds : null) != null) ? string.Join(",", Param.EntityIds) : null);
		ref(string, object) reference2 = ref buffer[3];
		SetEntityClientVisible? param2 = Param;
		reference2 = ("Visible", (param2 != null) ? new bool?(param2.Visible) : ((bool?)null));
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
