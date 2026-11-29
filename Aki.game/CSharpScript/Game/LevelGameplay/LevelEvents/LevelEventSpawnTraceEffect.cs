using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSpawnTraceEffect : LevelEventBase
{
	private int QuestId;

	public LevelEventSpawnTraceEffect(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "参数配置错误", default(ReadOnlySpan<(string, object)>));
		}
		else if (context.Type != EGeneralContextType.GeneralLogicTree || !(context is GeneralLogicTreeContext generalLogicTreeContext) || (int)generalLogicTreeContext.BtType != 1)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "该事件仅用于任务行为树内配置", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			QuestId = generalLogicTreeContext.TreeConfigId;
		}
	}

	protected override void OnReset()
	{
		QuestNewController.Instance.ClearQuestTraceEffect(QuestId);
	}
}
