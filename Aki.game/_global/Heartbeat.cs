using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extensions;
using CSharpScript.Game.Common.Event;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;

public class Heartbeat : Singleton
{
	private bool IsHeartBeatOpen;

	private bool IsWaitingResponse;

	private int CurTimeOutCount;

	public int TimeOutMaxCount;

	private int ConnectTimeOut;

	private int HeartbeatInterval;

	private int SinceLastSendTimeMs;

	private long LastTickMs;

	private TimerHandle? TickTimerHandle;

	private Action MaxTimeOutHandler;

	private HeartbeatDefine.EHeartBeatType? CurrentHeartBeatState;

	private static Heartbeat? _instance;

	public static Heartbeat Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Heartbeat();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public int GetHeartbeatInterval()
	{
		return HeartbeatInterval;
	}

	public void SendHeartbeatImmediately()
	{
		SinceLastSendTimeMs = 9999999;
	}

	public void SetMaxTimeOutHandler(Action handler)
	{
		MaxTimeOutHandler = handler;
	}

	public void BeginHeartBeat(HeartbeatDefine.EBeginHeartbeat reason)
	{
		IsHeartBeatOpen = true;
		IsWaitingResponse = false;
		LastTickMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		CurTimeOutCount = 0;
		SetHeartBeatMode(HeartbeatDefine.EHeartBeatType.NormalHeartBeat);
		SendHeartbeatImmediately();
		EventSystem.Instance.Emit(EEventName.StartHeartBeat);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("MaxTimeOutCount", TimeOutMaxCount);
		buffer[1] = ("ConnectTimeOut", ConnectTimeOut);
		buffer[2] = ("HeartbeatInterval", HeartbeatInterval);
		buffer[3] = ("Reason", reason.ToString());
		instance.Info((ELogModule)193, (ELogAuthor)8, "开启心跳", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void SetHeartBeatMode(HeartbeatDefine.EHeartBeatType type)
	{
		if (type != CurrentHeartBeatState)
		{
			CurrentHeartBeatState = type;
			switch (type)
			{
			case HeartbeatDefine.EHeartBeatType.NormalHeartBeat:
				TimeOutMaxCount = ConfigCommonParamById.GetIntConfig("normal_heartbeat_timeout_reconnect") ?? 3;
				ConnectTimeOut = ConfigCommonParamById.GetIntConfig("normal_heartbeat_timeout_ms") ?? 3000;
				HeartbeatInterval = ConfigCommonParamById.GetIntConfig("normal_heartbeat_interval_ms") ?? 7000;
				break;
			case HeartbeatDefine.EHeartBeatType.BattleHeartBeat:
				TimeOutMaxCount = ConfigCommonParamById.GetIntConfig("battle_heartbeat_timeout_reconnect") ?? 3;
				ConnectTimeOut = ConfigCommonParamById.GetIntConfig("battle_heartbeat_timeout_ms") ?? 900;
				HeartbeatInterval = ConfigCommonParamById.GetIntConfig("battle_heartbeat_interval_ms") ?? 1000;
				break;
			}
		}
	}

	public void StopHeartBeat(HeartbeatDefine.EStopHeartbeat reason)
	{
		IsHeartBeatOpen = false;
		int curTimeOutCount = CurTimeOutCount;
		CurTimeOutCount = 0;
		SetHeartBeatMode(HeartbeatDefine.EHeartBeatType.NormalHeartBeat);
		EventSystem.Instance.Emit(EEventName.StopHeartBeat);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("MaxTimeOutCount", TimeOutMaxCount);
		buffer[1] = ("ConnectTimeOut", ConnectTimeOut);
		buffer[2] = ("HeartbeatInterval", HeartbeatInterval);
		buffer[3] = ("TimeOutCount", curTimeOutCount);
		ref(string, object) reference = ref buffer[4];
		HeartbeatDefine.EStopHeartbeat eStopHeartbeat = reason;
		reference = ("Reason", eStopHeartbeat.ToString());
		instance.Info((ELogModule)193, (ELogAuthor)8, "结束心跳", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void AddTimeOutCount()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		CurTimeOutCount++;
		if (!IsHeartBeatOpen)
		{
			return;
		}
		Log.Instance.Info((ELogModule)193, (ELogAuthor)8, "心跳超时", new ReadOnlySpan<(string, object)>(("次数", (object)CurTimeOutCount)));
		if (CurTimeOutCount < TimeOutMaxCount)
		{
			SendHeartbeatImmediately();
			return;
		}
		TimerSystem.Instance.Next((TTimerAction)((float handleId) =>
		{
			MaxTimeOutHandler?.Invoke();
		}), (Stat)null, (string)null);
	}

	public void RegisterTick()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (TickTimerHandle == null)
		{
			TickTimerHandle = TimerSystem.Instance.Forever((TTimerAction)Tick, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void Tick(float deltaMs)
	{
		if (IsHeartBeatOpen)
		{
			long num = DateTimeOffset.Now.ToUnixTimeMilliseconds();
			float num2 = Math.Max(num - LastTickMs, deltaMs);
			SinceLastSendTimeMs += (int)num2;
			LastTickMs = num;
			if (SinceLastSendTimeMs >= HeartbeatInterval && !IsWaitingResponse)
			{
				SendHeartbeat();
			}
		}
	}

	private void SendHeartbeat()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SinceLastSendTimeMs = 0;
		HeartbeatRequest val = new HeartbeatRequest();
		FArrayBuffer antiData = FTpSafeProxy.GetAntiData2();
		if (antiData.Length != 0)
		{
			val.ReportData = ByteString.CopyFrom(ArrayBufferExtension.ToByteArray(antiData));
		}
		Net.Instance.Call((ERequestMessageId)1650, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HeartbeatResponse, ConnectTimeOut);
		IsWaitingResponse = true;
		EventSystem.Instance.Emit(EEventName.SendHeartbeat);
	}

	private void HeartbeatResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HeartbeatResponse val = (HeartbeatResponse)msg;
		IsWaitingResponse = false;
		if ((int)val == 0)
		{
			AddTimeOutCount();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Heartbeat? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Heartbeat()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
