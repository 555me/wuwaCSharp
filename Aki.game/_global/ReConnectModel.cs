using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Launcher;
using UnrealEngine;

[Model(0)]
public class ReConnectModel : ModelBase
{
	private bool DebugForeverTryReconnect;

	private int ReConnectIncId;

	private int ReConnectCount;

	private int TryReconnectCount;

	private EReConnectStatus ReConnectStatus;

	private int TotalReConnectCount;

	private readonly HashSet<int> RpcSet = new HashSet<int>();

	private int TryReConnectMaxCount;

	private int ReConnectMaxCount;

	private int CurIncId;

	private TimerHandle? ShowMaskTimer;

	private int SilentTimeMs = 1000;

	private int ServerChannelCloseSeconds = 60;

	private Action? DisconnectedFunctionInternal;

	private string ReconvTraceIdInternal = string.Empty;

	private ENetworkType LastNetworkTypeInternal = (ENetworkType)1;

	private UKuroNetworkChange? NetworkListenerInternal;

	private static ReConnectModel? _Instance;

	public int ServerChannelCloseTimeMs => ServerChannelCloseSeconds * 1000;

	public int GetTotalReConnectCount => TotalReConnectCount;

	public Action? DisconnectedFunction
	{
		get
		{
			return DisconnectedFunctionInternal;
		}
		set
		{
			DisconnectedFunctionInternal = value;
		}
	}

	public string ReconvTraceId
	{
		get
		{
			return ReconvTraceIdInternal;
		}
		set
		{
			ReconvTraceIdInternal = value;
		}
	}

	public ENetworkType LastNetworkType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return LastNetworkTypeInternal;
		}
		set
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("old", LastNetworkTypeInternal);
			buffer[1] = ("new", value);
			instance.Info((ELogModule)62, (ELogAuthor)31, "set LastNetworkType", (ReadOnlySpan<(string, object)>)buffer);
			LastNetworkTypeInternal = value;
		}
	}

	public UKuroNetworkChange NetworkListener
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (NetworkListenerInternal == null)
			{
				NetworkListenerInternal = new UKuroNetworkChange();
			}
			return NetworkListenerInternal;
		}
	}

	public static ReConnectModel Instance => _Instance;

	protected override bool OnInit()
	{
		ClearReconnectData();
		TotalReConnectCount = 0;
		TryReConnectMaxCount = ConfigCommonParamById.GetIntConfig("max_try_reconnect_count") ?? 3;
		ReConnectMaxCount = ConfigCommonParamById.GetIntConfig("reconnect_count_per_try") ?? 3;
		ServerChannelCloseSeconds = ConfigCommonParamById.GetIntConfig("reconnect_channel_close_seconds") ?? 60;
		SilentTimeMs = ConfigCommonParamById.GetIntConfig("reconnect_show_mask_timeout_ms") ?? 1000;
		if (!UKismetSystemLibrary.GetCommandLine().Contains("-InfinityReconnect"))
		{
			DebugForeverTryReconnect = false;
		}
		else
		{
			DebugForeverTryReconnect = true;
			Log.Instance.Info((ELogModule)62, (ELogAuthor)42, "[InfinityReconnect] Enable infinity reconnect.", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	protected override bool OnClear()
	{
		ClearReconnectData();
		return true;
	}

	public void ClearReconnectData()
	{
		ReConnectCount = 0;
		TryReconnectCount = 0;
		ResetReconnectStatus();
		ReconvTraceId = string.Empty;
	}

	public void AddRpc(int rpcId)
	{
		RpcSet.Add(rpcId);
	}

	public void DelRpc(int rpcId)
	{
		RpcSet.Remove(rpcId);
	}

	public bool IsRpcEmpty()
	{
		return RpcSet.Count <= 0;
	}

	public string GetUnResponsedRpcStr()
	{
		string text = string.Empty;
		foreach (int item in RpcSet)
		{
			text += $"[{item}]";
		}
		return text;
	}

	public bool IsReConnectMaxCount()
	{
		return ReConnectCount > ReConnectMaxCount;
	}

	public int GetReConnectCount()
	{
		return ReConnectCount;
	}

	public void ReSetReConnectCount()
	{
		ReConnectCount = 0;
	}

	public int AddReConnectCount()
	{
		ReConnectCount++;
		TotalReConnectCount++;
		return ReConnectCount;
	}

	public bool IsTryMaxCount()
	{
		if (DebugForeverTryReconnect)
		{
			return false;
		}
		return TryReconnectCount >= TryReConnectMaxCount;
	}

	public void AddTryCount()
	{
		TryReconnectCount++;
	}

	public int GetTryCount()
	{
		return TryReconnectCount;
	}

	public EReConnectStatus GetReConnectStatus()
	{
		return ReConnectStatus;
	}

	public void ResetReconnectStatus()
	{
		ReConnectStatus = EReConnectStatus.NoReConnect;
	}

	public void SetReconnectDoing()
	{
		ReConnectStatus = EReConnectStatus.ReConnectDoing;
	}

	public void CancelShowMaskTimer()
	{
		if (ShowMaskTimer != null)
		{
			TimerSystem.Instance.Remove(ShowMaskTimer);
			ShowMaskTimer = null;
		}
	}

	public void StartShowMaskTimer(Action callback)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		ShowMaskTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			callback();
			ShowMaskTimer = null;
		}), (float)SilentTimeMs, (Stat)null, (string)null, true, 1f);
	}

	public void SetCurIncId()
	{
		CurIncId = ReConnectIncId;
	}

	public bool IsReConnectIdSame()
	{
		return CurIncId == ReConnectIncId;
	}

	public void AddReConnectIncId()
	{
		ReConnectIncId++;
	}

	public static ReConnectModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ReConnectModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ReConnectModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ReConnectModel()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
	}
}
