using System;
using Aki.Protocol;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

public sealed class FixedHookNetGateway(long sessionToken, Action onLockFailure) : ISceneInteractHookNetGateway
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

	private bool FinishRequested;

	private Nullable PendingExitWay;

	private EHookRequestState State;

	private long TargetEntityId;

	public void SendHookStartRequest(long entityId)
	{
		if (State != EHookRequestState.NotStarted)
		{
			LogDuplicateRequest("Start", entityId);
			return;
		}
		TargetEntityId = entityId;
		State = EHookRequestState.StartPending;
		HookLockPointRequest val = HookLockPointRequest.Create();
		val.EntityId = entityId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", "Start");
		buffer[2] = ("ServerEntityId", entityId);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 发送协议请求", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)19896, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			HookLockPointResponse val2 = (HookLockPointResponse)message;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				if (State == EHookRequestState.StartPending)
				{
					State = EHookRequestState.Started;
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("SessionToken", sessionToken);
					buffer2[1] = ("RequestType", "Start");
					buffer2[2] = ("ServerEntityId", entityId);
					buffer2[3] = ("Result", val2.ErrorCode);
					instance2.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] Start 响应成功", (ReadOnlySpan<(string, object)>)buffer2);
					FlushPendingExit();
				}
			}
			else if (State == EHookRequestState.StartPending)
			{
				State = EHookRequestState.StartFailed;
				PendingExitWay = null;
				FinishRequested = false;
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("SessionToken", sessionToken);
				buffer3[1] = ("RequestType", "Start");
				buffer3[2] = ("ServerEntityId", entityId);
				buffer3[3] = ("Result", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance3.Error((ELogModule)76, (ELogAuthor)80, "[定点钩锁] Start 响应失败", (ReadOnlySpan<(string, object)>)buffer3);
				onLockFailure();
			}
		}), 0);
	}

	public void SendHookExitRequest(long entityId, bool isInterrupted)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!IsTargetEntity(entityId))
		{
			return;
		}
		bool flag = PendingExitWay.HasValue;
		if (!flag)
		{
			EHookRequestState state = State;
			bool flag2 = (uint)(state - 4) <= 5u;
			flag = flag2;
		}
		if (flag)
		{
			LogDuplicateRequest("Exit", entityId);
			return;
		}
		HookLockPointExitWay val = (HookLockPointExitWay)(!isInterrupted);
		if (State == EHookRequestState.StartPending)
		{
			PendingExitWay = val;
			return;
		}
		if (State == EHookRequestState.Started)
		{
			SendExitRequest(val);
			return;
		}
		LogInvalidRequestOrder("Exit", entityId, $"Current state: {State}");
	}

	public void SendHookFinishRequest(long entityId)
	{
		if (!IsTargetEntity(entityId))
		{
			return;
		}
		bool flag = FinishRequested;
		EHookRequestState state;
		if (!flag)
		{
			state = State;
			bool flag2 = (uint)(state - 7) <= 2u;
			flag = flag2;
		}
		if (flag)
		{
			LogDuplicateRequest("Finish", entityId);
			return;
		}
		state = State;
		if ((state == EHookRequestState.NotStarted || state == EHookRequestState.StartFailed || state == EHookRequestState.ExitFailed) ? true : false)
		{
			LogInvalidRequestOrder("Finish", entityId, $"Current state: {State}");
			return;
		}
		FinishRequested = true;
		if (State == EHookRequestState.Exited)
		{
			SendFinishRequest();
		}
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
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		State = EHookRequestState.ExitPending;
		HookLockPointExitRequest val = HookLockPointExitRequest.Create();
		val.EntityId = TargetEntityId;
		val.HookLockPointExitWay = exitWay;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", "Exit");
		buffer[2] = ("ServerEntityId", TargetEntityId);
		buffer[3] = ("Reason", val.HookLockPointExitWay);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 发送协议请求", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)17775, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (State == EHookRequestState.ExitPending)
			{
				HookLockPointExitResponse val2 = (HookLockPointExitResponse)message;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					State = EHookRequestState.Exited;
					LogResponse("Exit", TargetEntityId, val2.ErrorCode);
					if (FinishRequested)
					{
						SendFinishRequest();
					}
				}
				else
				{
					State = EHookRequestState.ExitFailed;
					FinishRequested = false;
					LogResponseError("Exit", TargetEntityId, (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				}
			}
		}), 0);
	}

	private void SendFinishRequest()
	{
		State = EHookRequestState.FinishPending;
		HookLockPointFinishRequest val = HookLockPointFinishRequest.Create();
		val.EntityId = TargetEntityId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", "Finish");
		buffer[2] = ("ServerEntityId", TargetEntityId);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 发送协议请求", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)21258, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (State == EHookRequestState.FinishPending)
			{
				HookLockPointFinishResponse val2 = (HookLockPointFinishResponse)message;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					State = EHookRequestState.Finished;
					LogResponse("Finish", TargetEntityId, val2.ErrorCode);
				}
				else
				{
					State = EHookRequestState.FinishFailed;
					LogResponseError("Finish", TargetEntityId, (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				}
			}
		}), 0);
	}

	private bool IsTargetEntity(long entityId)
	{
		if (State != EHookRequestState.NotStarted && TargetEntityId == entityId)
		{
			return true;
		}
		LogInvalidRequestOrder("Target", entityId, $"Current state: {State}, target: {TargetEntityId}");
		return false;
	}

	private void LogResponse(string requestType, long entityId, ErrorCode errorCode)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", entityId);
		buffer[3] = ("Result", errorCode);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 协议响应成功", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogResponseError(string requestType, long entityId, Nullable errorCode)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("SessionToken", sessionToken);
		buffer[1] = ("RequestType", requestType);
		buffer[2] = ("ServerEntityId", entityId);
		buffer[3] = ("Result", errorCode);
		instance.Error((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 协议响应失败", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogDuplicateRequest(string requestType, long entityId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RequestType", requestType);
		buffer[1] = ("ServerEntityId", entityId);
		buffer[2] = ("SessionToken", sessionToken);
		instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 忽略同一会话内的重复服务器请求", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogInvalidRequestOrder(string requestType, long entityId, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("RequestType", requestType);
		buffer[1] = ("ServerEntityId", entityId);
		buffer[2] = ("SessionToken", sessionToken);
		buffer[3] = ("Reason", reason);
		instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] 忽略顺序无效的服务器请求", (ReadOnlySpan<(string, object)>)buffer);
	}
}
