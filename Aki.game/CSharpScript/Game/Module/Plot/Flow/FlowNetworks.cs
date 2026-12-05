using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowNetworks
{
	public static void Register()
	{
		Net.Instance.Register((ENotifyMessageId)25049, (Action<IMessage, CallbackStatus>)HandleFlowStartNotify);
		Net.Instance.Register((ENotifyMessageId)29697, (Action<IMessage, CallbackStatus>)HandleFlowEndNotify);
		Net.Instance.Register((ENotifyMessageId)21217, (Action<IMessage, CallbackStatus>)HandleFlowSkipBlackScreenNotify);
	}

	public static void UnRegister()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25049);
		Net.Instance.UnRegister((ENotifyMessageId)29697);
		Net.Instance.UnRegister((ENotifyMessageId)21217);
	}

	private static void HandleFlowStartNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlowStartNotify notify = (FlowStartNotify)msg;
		FlowController.Instance.StartNotify(notify);
	}

	private static void HandleFlowEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlowEndNotify notify = (FlowEndNotify)msg;
		FlowController.Instance.EndNotify(notify);
	}

	private static void HandleFlowSkipBlackScreenNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlowServerSkipNotify notify = (FlowServerSkipNotify)msg;
		FlowController.Instance.SkipBlackScreenNotify(notify);
	}

	public static void RequestGmFinish()
	{
		ChatRequest val = ChatRequest.Create();
		val.ChannelId = 0;
		val.Content = "@skipflow";
		Net.Instance.Call((ERequestMessageId)28634, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	public static void RequestAction(long flowIncId, int actionId, Action<ErrorCode>? callback)
	{
		FlowActionRequest val = FlowActionRequest.Create();
		val.FlowIncId = flowIncId;
		val.ActionId = actionId;
		Net.Instance.Call((ERequestMessageId)22962, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			FlowActionResponse val2 = (FlowActionResponse)msg;
			if (callback != null)
			{
				callback(val2.Code);
			}
			HandleErrorCode(val2.Code, 29872);
		}), 0);
	}

	public static void RequestFlowEnd(long flowIncId, bool isSkip, List<(int, List<(int, int)>)> optionList, Action<long, Nullable>? callback = null, bool clientError = false)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		FlowEndRequest val = FlowEndRequest.Create();
		val.FlowIncId = flowIncId;
		val.IsSkip = isSkip;
		new Dictionary<string, FlowOptionInfoList>();
		foreach (var option in optionList)
		{
			int item = option.Item1;
			List<(int, int)> item2 = option.Item2;
			FlowOptionInfoList val2 = new FlowOptionInfoList();
			foreach (var item3 in item2)
			{
				FlowOptionInfo val3 = new FlowOptionInfo
				{
					TalkId = item3.Item1,
					OptionIndex = item3.Item2
				};
				val2.OptionIndexList.Add(val3);
			}
			val.OptionInfos.Add(item, val2);
		}
		val.ClientError = clientError;
		Net.Instance.Call((ERequestMessageId)26672, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			FlowEndResponse val4 = (FlowEndResponse)msg;
			if (val4 == null)
			{
				FlowController.Instance.LogError("请求完成剧情时网络错误", default(ReadOnlySpan<(string, object)>));
				callback?.Invoke(flowIncId, null);
			}
			else
			{
				HandleErrorCode(val4.Code, 29872);
				callback?.Invoke(flowIncId, val4.Code);
			}
		}), 0);
	}

	public static void RequestFlowRestart(long flowIncId)
	{
		FlowRestartRequest val = FlowRestartRequest.Create();
		val.FlowIncId = flowIncId;
		Net.Instance.Call((ERequestMessageId)24285, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			FlowRestartResponse val2 = (FlowRestartResponse)msg;
			if (val2 == null)
			{
				FlowController.Instance.LogError("请求重启剧情时网络错误", ("flowIncId", (object)flowIncId));
			}
			else if ((int)val2.Code != 0)
			{
				FlowController.Instance.LogError("请求重启剧情失败", ("flowIncId", (object)flowIncId));
			}
		}), 0);
	}

	public static void RequestSeqEndPosition(FlowContext context, IVector location, IRotator rotation)
	{
		if (!context.IsServerNotify)
		{
			return;
		}
		FlowSeqSetPlayerPosRequest val = FlowSeqSetPlayerPosRequest.Create();
		val.FlowIncId = context.FlowIncId;
		val.TalkActionId = context.CurShowTalkActionId;
		val.TalkId = context.CurTalkId;
		val.X = (float)((IVector2D)location).X;
		val.Y = (float)((IVector2D)location).Y;
		val.Z = (float)location.Z;
		val.A = rotation.Yaw;
		long incId = context.FlowIncId;
		Net.Instance.Call((ERequestMessageId)29398, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			FlowSeqSetPlayerPosResponse val2 = (FlowSeqSetPlayerPosResponse)msg;
			if (val2 == null)
			{
				FlowController.Instance.LogError("请求Seq最终位置时网络错误", ("flowIncId", (object)incId));
			}
			else if ((int)val2.Code != 0)
			{
				FlowController.Instance.LogError("请求Seq最终位置失败", ("flowIncId", (object)incId));
			}
		}), 0);
	}

	private static void HandleErrorCode(ErrorCode code, int messageId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((int)code == 600084)
		{
			FlowController.Instance.LogError("请求服务器完成剧情失败", default(ReadOnlySpan<(string, object)>));
		}
		else if ((int)code == 600085)
		{
			FlowController.Instance.LogError("请求服务器剧情行为失败", default(ReadOnlySpan<(string, object)>));
			ErrorCodeController.Instance.OpenErrorCodeTipView(code, messageId);
		}
	}

	public static void RequestSafeTeleport(long flowIncId, Action<bool> callback)
	{
		FlowTeleportToPlotPosRequest val = FlowTeleportToPlotPosRequest.Create();
		val.FlowIncId = flowIncId;
		Net.Instance.Call((ERequestMessageId)20939, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			FlowTeleportToPlotPosResponse val2 = (FlowTeleportToPlotPosResponse)msg;
			if (val2 == null || (int)val2.Code != 0)
			{
				FlowController.Instance.LogError("请求服务器传送到剧情起始点失败", default(ReadOnlySpan<(string, object)>));
				callback(obj: false);
			}
			else
			{
				callback(obj: true);
			}
		}), 0);
	}
}
