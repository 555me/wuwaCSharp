using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public sealed class MechaRangedCollectNetGateway(long sessionToken)
{
	private bool BatchTargetsCollectSent;

	private bool BatchTargetsResponseHandled;

	private bool MainTargetCollectSent;

	private bool MainTargetResponseHandled;

	public void SendBatchCollect(int instId, long mainTargetEntityId, List<long>? batchTargetEntityIds, Action? onCollectSucceeded, Func<bool>? tryHandleCollectFailed)
	{
		if (mainTargetEntityId == 0L)
		{
			if (BatchTargetsCollectSent)
			{
				LogDuplicateRequest("BatchTargetsCollect", mainTargetEntityId);
				return;
			}
			BatchTargetsCollectSent = true;
		}
		else
		{
			if (MainTargetCollectSent)
			{
				LogDuplicateRequest("MainTargetCollect", mainTargetEntityId);
				return;
			}
			MainTargetCollectSent = true;
		}
		HookLockBatchCollectRequest val = HookLockBatchCollectRequest.Create();
		val.InstId = instId;
		val.EntityId = mainTargetEntityId;
		if (batchTargetEntityIds != null)
		{
			val.BatchIds.AddRange((IEnumerable<long>)batchTargetEntityIds);
		}
		string requestType = ((mainTargetEntityId == 0L) ? "BatchTargetsCollect" : "MainTargetCollect");
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", mainTargetEntityId);
		buffer[3] = ("TargetCount", batchTargetEntityIds?.Count ?? 0);
		instance.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 发送采集协议请求", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)22476, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			if (mainTargetEntityId == 0L)
			{
				if (BatchTargetsResponseHandled)
				{
					return;
				}
				BatchTargetsResponseHandled = true;
			}
			else
			{
				if (MainTargetResponseHandled)
				{
					return;
				}
				MainTargetResponseHandled = true;
			}
			HookLockBatchCollectResponse val2 = (HookLockBatchCollectResponse)message;
			if (val2 == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("SessionToken", sessionToken);
				buffer2[1] = ("RequestType", requestType);
				buffer2[2] = ("ServerEntityId", mainTargetEntityId);
				buffer2[3] = ("Result", "NullResponse");
				instance2.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 采集协议响应为空", (ReadOnlySpan<(string, object)>)buffer2);
				tryHandleCollectFailed?.Invoke();
			}
			else if ((int)val2.ErrorCode == 0)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("SessionToken", sessionToken);
				buffer3[1] = ("RequestType", requestType);
				buffer3[2] = ("ServerEntityId", mainTargetEntityId);
				buffer3[3] = ("Result", val2.ErrorCode);
				instance3.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 采集协议响应成功", (ReadOnlySpan<(string, object)>)buffer3);
				onCollectSucceeded?.Invoke();
			}
			else
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
				buffer4[0] = ("SessionToken", sessionToken);
				buffer4[1] = ("RequestType", requestType);
				buffer4[2] = ("ServerEntityId", mainTargetEntityId);
				buffer4[3] = ("Result", val2.ErrorCode);
				instance4.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 采集协议响应失败", (ReadOnlySpan<(string, object)>)buffer4);
				tryHandleCollectFailed?.Invoke();
			}
		}), 0);
	}

	private void LogDuplicateRequest(string requestType, long entityId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RequestType", requestType);
		buffer[1] = ("ServerEntityId", entityId);
		buffer[2] = ("SessionToken", sessionToken);
		instance.Warn((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 忽略同一会话内的重复服务器请求", (ReadOnlySpan<(string, object)>)buffer);
	}
}
