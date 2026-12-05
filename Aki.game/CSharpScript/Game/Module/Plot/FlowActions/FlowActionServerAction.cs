using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionServerAction : FlowActionBase
{
	private bool IsAutoFinish;

	public override void Execute(ActionInfo actionInfo, FlowContext context, bool isAutoFinish)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("", actionInfo.Name);
		buffer[1] = ("actionId", actionInfo.ActionId);
		buffer[2] = ("background", context.IsBackground);
		instance.Info((ELogModule)112, (ELogAuthor)17, "===>服务器剧情行为开始", (ReadOnlySpan<(string, object)>)buffer);
		Context = context;
		ActionInfo = actionInfo;
		IsAutoFinish = isAutoFinish;
		if (!Context.IsServerNotify)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "非服务器触发的剧情无法使用服务器行为！", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: true);
			return;
		}
		if (context.IsBackground)
		{
			OnBackgroundExecute();
		}
		else
		{
			OnExecute();
		}
		if (IsAutoFinish)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnExecute()
	{
		RequestServerAction(!IsAutoFinish);
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}

	protected void RequestServerAction(bool endWhenResponse = false, Action<ErrorCode>? callback = null)
	{
		long? num = Context?.FlowIncId;
		ActionInfo? actionInfo = ActionInfo;
		int? num2 = ((actionInfo != null) ? actionInfo.ActionId : ((int?)null));
		if (!num.HasValue || !num2.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Context", Context);
			buffer[1] = ("ActionInfo", ActionInfo);
			instance.Error((ELogModule)112, (ELogAuthor)80, "服务器行为请求参数异常！", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		FlowNetworks.RequestAction(num.Value, num2.Value, (ErrorCode code) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			callback?.Invoke(code);
			if (endWhenResponse)
			{
				FinishExecute(isSuccess: true);
			}
		});
	}
}
