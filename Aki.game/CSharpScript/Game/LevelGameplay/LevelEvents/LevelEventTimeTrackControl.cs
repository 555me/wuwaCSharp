using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.TimeTrackControl;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTimeTrackControl : LevelEventBase
{
	public LevelEventTimeTrackControl(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(inParams is ActionTimeTrackControl { EntityId: var entityId } actionTimeTrackControl))
		{
			Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:LevelEventTimeTrackControl params转换失败", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		EntityHandle? entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null || !entity.Valid)
		{
			Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:LevelEventTimeTrackControl entity不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			TsInteractionUtils.RegisterOpenViewName(EUiViewName.TimeTrackControlView);
			TimeTrackController.Instance.OpenTimeTrackControlView(entityId, actionTimeTrackControl.ConfigIndex, OnResponse);
		}
	}

	private void OnResponse(bool isSuccess)
	{
		FinishExecute(isSuccess);
	}
}
