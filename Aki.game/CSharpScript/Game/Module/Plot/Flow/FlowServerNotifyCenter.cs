using System;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.LevelLoading;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowServerNotifyCenter : ControllerAssistantBase
{
	protected override void OnDestroy()
	{
	}

	public void HandleFlowStartNotify(FlowStartNotify notify)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		long flowIncId = notify.FlowIncId;
		GeneralContext context = LevelGeneralContextUtil.CreateByServerContext(notify.GameCtx);
		GameCtxPb gameCtx = notify.GameCtx;
		if (gameCtx != null && (int)gameCtx.CtxType == 29)
		{
			PlotModel.Instance.PlotConfig.IsGmPlayPlotOnce = true;
		}
		Vector pos = null;
		if (notify.HasPlotPos)
		{
			if (notify.PlotPos == null)
			{
				FlowController.Instance.LogError("未配置剧情坐标点", ("incId", (object)flowIncId));
			}
			else
			{
				pos = Vector.Create((double)notify.PlotPos.X, (double)notify.PlotPos.Y, (double)notify.PlotPos.Z);
			}
		}
		FlowController.Instance.StartFlow(notify.FlowListName, notify.FlowId, notify.StateId, context, flowIncId, isServerNotify: true, notify.Async, notify.IsSkip, pos);
	}

	public void HandleFlowEndNotify(FlowEndNotify notify)
	{
		long value = MathUtils.Instance.LongToNumber(notify.FlowIncId);
		FlowController.Instance.FinishFlow("服务器剧情通知打断剧情", value, isServerEnd: true);
	}

	public void HandleFlowSkipBlackScreenNotify(FlowServerSkipNotify? notify)
	{
		if (notify != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", notify.FlowListName);
			buffer[1] = ("FlowId", notify.FlowId);
			buffer[2] = ("StateId", notify.StateId);
			buffer[3] = ("FadeOutScreen", notify.FadeOutScreen);
			instance.Info((ELogModule)112, (ELogAuthor)46, "服务器跳过剧情，检查是否有黑幕", (ReadOnlySpan<(string, object)>)buffer);
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, $"ServerNotifySkipFlow_{notify.FlowId}_{notify.StateId}");
		}
	}
}
