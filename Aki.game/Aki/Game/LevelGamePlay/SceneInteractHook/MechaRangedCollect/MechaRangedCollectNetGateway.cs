using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public sealed class MechaRangedCollectNetGateway(long sessionToken)
{
	private enum EHookRequestState
	{
		NotStarted,
		StartPending,
		Started,
		StartFailed,
		ExitPending,
		Exited,
		ExitFailed,
		FinishPending,
		Finished,
		FinishFailed
	}

	private bool BatchTargetsCollectSent;

	private bool BatchTargetsResponseHandled;

	private bool MainTargetCollectSent;

	private bool MainTargetResponseHandled;

	private bool ExitRequested;

	private bool FinishRequested;

	private bool HookFaulted;

	private Nullable PendingExitWay;

	private EHookRequestState HookState;

	private long HookTargetEntityId;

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

	public void SendHookStart(long entityId)
	{
		if (HookFaulted)
		{
			return;
		}
		if (HookState != EHookRequestState.NotStarted)
		{
			LogDuplicateRequest("HookStart", entityId);
			return;
		}
		HookTargetEntityId = entityId;
		HookState = EHookRequestState.StartPending;
		HookLockPointRequest val = HookLockPointRequest.Create();
		val.EntityId = entityId;
		LogHookSend("HookStart", entityId);
		Net.Instance.Call((ERequestMessageId)19896, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (HookState == EHookRequestState.StartPending)
			{
				HookLockPointResponse val2 = (HookLockPointResponse)message;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					HookState = EHookRequestState.Started;
					LogHookResponse("HookStart", entityId, val2.ErrorCode);
					FlushPendingExit();
				}
				else
				{
					HookState = EHookRequestState.StartFailed;
					PendingExitWay = null;
					FinishRequested = false;
					LogHookResponseError("HookStart", entityId, (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				}
			}
		}), 0);
	}

	public void SendHookExit(long entityId, bool isInterrupted)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (HookFaulted || IsHookDropped())
		{
			return;
		}
		if (HookState == EHookRequestState.NotStarted)
		{
			LogHookNotStarted("HookExit", entityId);
		}
		else
		{
			if (!IsHookTarget(entityId))
			{
				return;
			}
			if (ExitRequested)
			{
				LogDuplicateRequest("HookExit", entityId);
				return;
			}
			ExitRequested = true;
			HookLockPointExitWay val = (HookLockPointExitWay)(!isInterrupted);
			if (HookState == EHookRequestState.StartPending)
			{
				PendingExitWay = val;
			}
			else
			{
				SendExitRequest(val);
			}
		}
	}

	public void SendHookFinish(long entityId)
	{
		if (HookFaulted || IsHookDropped())
		{
			return;
		}
		if (HookState == EHookRequestState.NotStarted)
		{
			LogHookNotStarted("HookFinish", entityId);
		}
		else
		{
			if (!IsHookTarget(entityId))
			{
				return;
			}
			if (!ExitRequested)
			{
				ReportInvalidHookOrder("HookFinish", entityId, "Finish before Exit");
				return;
			}
			if (FinishRequested)
			{
				LogDuplicateRequest("HookFinish", entityId);
				return;
			}
			FinishRequested = true;
			if (HookState == EHookRequestState.Exited)
			{
				SendFinishRequest();
			}
		}
	}

	private bool IsHookDropped()
	{
		EHookRequestState hookState = HookState;
		if (hookState == EHookRequestState.StartFailed || hookState == EHookRequestState.ExitFailed)
		{
			return true;
		}
		return false;
	}

	private bool IsHookTarget(long entityId)
	{
		if (HookTargetEntityId == entityId)
		{
			return true;
		}
		ReportInvalidHookOrder("HookTarget", entityId, $"Target: {HookTargetEntityId}");
		return false;
	}

	private void FlushPendingExit()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable pendingExitWay = PendingExitWay;
		if (pendingExitWay.HasValue)
		{
			HookLockPointExitWay valueOrDefault = pendingExitWay.GetValueOrDefault();
			PendingExitWay = null;
			SendExitRequest(valueOrDefault);
		}
	}

	private void SendExitRequest(HookLockPointExitWay exitWay)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		HookState = EHookRequestState.ExitPending;
		HookLockPointExitRequest val = HookLockPointExitRequest.Create();
		val.EntityId = HookTargetEntityId;
		val.HookLockPointExitWay = exitWay;
		LogHookSend("HookExit", HookTargetEntityId, exitWay);
		Net.Instance.Call((ERequestMessageId)17775, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (HookState == EHookRequestState.ExitPending)
			{
				HookLockPointExitResponse val2 = (HookLockPointExitResponse)message;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					HookState = EHookRequestState.Exited;
					LogHookResponse("HookExit", HookTargetEntityId, val2.ErrorCode);
					if (FinishRequested)
					{
						SendFinishRequest();
					}
				}
				else
				{
					HookState = EHookRequestState.ExitFailed;
					FinishRequested = false;
					LogHookResponseError("HookExit", HookTargetEntityId, (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				}
			}
		}), 0);
	}

	private void SendFinishRequest()
	{
		HookState = EHookRequestState.FinishPending;
		HookLockPointFinishRequest val = HookLockPointFinishRequest.Create();
		val.EntityId = HookTargetEntityId;
		LogHookSend("HookFinish", HookTargetEntityId);
		Net.Instance.Call((ERequestMessageId)21258, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (HookState == EHookRequestState.FinishPending)
			{
				HookLockPointFinishResponse val2 = (HookLockPointFinishResponse)message;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					HookState = EHookRequestState.Finished;
					LogHookResponse("HookFinish", HookTargetEntityId, val2.ErrorCode);
				}
				else
				{
					HookState = EHookRequestState.FinishFailed;
					LogHookResponseError("HookFinish", HookTargetEntityId, (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				}
			}
		}), 0);
	}

	private void ReportInvalidHookOrder(string requestType, long entityId, string reason)
	{
		HookFaulted = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("RequestType", requestType);
		buffer[1] = ("ServerEntityId", entityId);
		buffer[2] = ("SessionToken", sessionToken);
		buffer[3] = ("State", HookState);
		buffer[4] = ("Reason", reason);
		instance.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 钩锁请求顺序错误,忽略后续钩锁请求", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogHookNotStarted(string requestType, long entityId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RequestType", requestType);
		buffer[1] = ("ServerEntityId", entityId);
		buffer[2] = ("SessionToken", sessionToken);
		instance.Warn((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 钩锁 Start 未发出,忽略上报", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogHookSend(string requestType, long entityId, Nullable exitWay = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", entityId);
		buffer[3] = ("Reason", exitWay);
		instance.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 发送钩锁协议请求", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogHookResponse(string requestType, long entityId, ErrorCode errorCode)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", entityId);
		buffer[3] = ("Result", errorCode);
		instance.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 钩锁协议响应成功", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogHookResponseError(string requestType, long entityId, Nullable errorCode)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", entityId);
		buffer[3] = ("Result", errorCode);
		instance.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 钩锁协议响应失败", (ReadOnlySpan<(string, object)>)buffer);
	}
}
