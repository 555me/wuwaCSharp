using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClientPlayFlow : LevelEventBase
{
	private PlayFlow? FlowInfo;

	private long? FlowIncId;

	public LevelEventClientPlayFlow(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FlowInfo = (PlayFlow?)(object)((inParams is PlayFlow) ? inParams : null);
		if (FlowInfo == null)
		{
			FinishExecute(value: true);
			return;
		}
		if (!FlowConfig.Instance.GetFlowIsClientFlow(FlowInfo.FlowListName, FlowInfo.FlowId, FlowInfo.StateId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Params", inParams);
			buffer[1] = ("Context", context);
			instance.Error((ELogModule)122, (ELogAuthor)7, "LevelEventClientPlayFlow: 目标流程未标记为客户端剧情(IsClientFlow=false)", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: true);
			return;
		}
		switch (context.Type)
		{
		case EGeneralContextType.Trigger:
		{
			if ((context as TriggerContext).IsClientTrigger)
			{
				DoStartFlow(context);
				break;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Params", inParams);
			buffer3[1] = ("Context", context);
			instance3.Error((ELogModule)122, (ELogAuthor)7, "非客户端触发器触发了客户端剧情(不播放)，请检查配置", (ReadOnlySpan<(string, object)>)buffer3);
			FinishExecute(value: true);
			break;
		}
		case EGeneralContextType.Entity:
			DoStartFlow(context);
			break;
		default:
		{
			Log instance2 = Log.Instance;
			string text = $"ClientPlayFlow 没有支持的类型 {context.Type}";
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Params", inParams);
			buffer2[1] = ("Context", context);
			instance2.Error((ELogModule)122, (ELogAuthor)7, text, (ReadOnlySpan<(string, object)>)buffer2);
			FinishExecute(value: true);
			break;
		}
		}
	}

	private void DoStartFlow(GeneralContext context)
	{
		if (IsAsync)
		{
			FlowController.Instance.StartFlow(FlowInfo.FlowListName, FlowInfo.FlowId, FlowInfo.StateId, context, 0L);
			FinishExecute(value: true);
		}
		else
		{
			FlowIncId = FlowController.Instance.StartFlow(FlowInfo.FlowListName, FlowInfo.FlowId, FlowInfo.StateId, context, 0L);
			EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		}
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		if (FlowInfo == null || !FlowIncId.HasValue)
		{
			FinishExecute(value: true);
		}
		else if (plotResult.FlowIncId == FlowIncId.Value && !(plotResult.FlowListName != FlowInfo.FlowListName) && plotResult.StateId == FlowInfo.StateId && plotResult.FlowId == FlowInfo.FlowId)
		{
			EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
			FinishExecute(value: true);
		}
	}

	protected override void OnReset()
	{
		FlowInfo = null;
		FlowIncId = null;
		if (EventSystem.Instance.Has<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd))
		{
			EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		}
	}
}
