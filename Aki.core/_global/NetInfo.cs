using System;
using System.Collections.Generic;
using CSharpScript.Core.Net;

public class NetInfo : Singleton
{
	private float RttMsInternal;

	public readonly int TcpMaxRetry = 1;

	private static NetInfo? _instance;

	public float RttMs => RttMsInternal;

	public string LoginTraceId { get; set; }

	public string Token { get; set; }

	public string DeviceId { get; set; }

	public List<NetHostInfo>? UdpHosts { get; set; }

	public List<NetHostInfo>? TcpHosts { get; set; }

	public int TcpRatio { get; set; }

	public int TcpRetry { get; set; }

	public bool DisableCrc { get; set; }

	public static NetInfo Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new NetInfo();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetRttMs(int rttMs)
	{
		if ((float)rttMs < RttMsInternal)
		{
			RttMsInternal = rttMs;
		}
		else
		{
			RttMsInternal = RttMsInternal * 0.9f + (float)rttMs * 0.1f;
		}
		if (PerfSight.Instance.IsEnable)
		{
			PerfSight.Instance.PostNetworkLatency(rttMs);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		NetInfo? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static NetInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
