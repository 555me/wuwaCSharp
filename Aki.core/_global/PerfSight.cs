using System;
using System.Text.RegularExpressions;
using CSharpScript.Core.Common;
using UnrealEngine;
using UnrealEngine.Service;

public class PerfSight : Singleton
{
	public static Func<bool> IsGlobalAreaHook;

	private const bool DEBUG_LOG = false;

	private const string APP_ID_LOCAL = "688476493";

	private const string APP_ID_GLOBAL = "424155224";

	private const string RENDER_REPORT_CVAR = "Kuro.RenderPerfSight.Enable";

	public bool IsEnable = true;

	private static PerfSight? _instance;

	public bool IsManagedReportingEnabled { get; private set; } = true;

	public static PerfSight Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PerfSight();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize()
	{
		foreach (Match item in Regex.Matches(UKismetSystemLibrary.GetCommandLine(), "(?:[^\\s\"]|\"[^\"]*\")+"))
		{
			string text = item.Value;
			if (text.Length >= 2 && text[0] == '"')
			{
				string text2 = text;
				if (text2[text2.Length - 1] == '"')
				{
					string text3 = text;
					text = text3.Substring(1, text3.Length - 1 - 1);
				}
			}
			if (string.Equals(text, "-DisablePerfSight", StringComparison.OrdinalIgnoreCase))
			{
				IsEnable = false;
				IsManagedReportingEnabled = false;
				IConsoleManager.SetConsoleVariable("Kuro.RenderPerfSight.Enable", 0, (EConsoleVariableFlags)150994944);
				break;
			}
		}
		if (!IsEnable)
		{
			return true;
		}
		bool flag = IsGlobalAreaHook?.Invoke() ?? false;
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			if (flag)
			{
				UPerfSightHelper.SetPCServerURL("pc.perfsight.wetest.net");
			}
			else
			{
				UPerfSightHelper.SetPCServerURL("pc.perfsight.qq.com");
			}
		}
		if (flag)
		{
			UPerfSightHelper.InitContext("424155224");
		}
		else
		{
			UPerfSightHelper.InitContext("688476493");
		}
		return true;
	}

	public void SetPcAppVersion(string version)
	{
		UPerfSightHelper.SetPCAppVersion(version);
	}

	public void SetVersionIden(string version)
	{
		UPerfSightHelper.SetVersionIden(version);
	}

	public void PostEvent(int key, string? info = null)
	{
		if (IsManagedReportingEnabled)
		{
			UPerfSightHelper.PostEvent(key, info);
		}
	}

	public void MarkLevelLoad(string sceneName, int? quality = null)
	{
		UPerfSightHelper.MarkLevelLoad(sceneName, quality.GetValueOrDefault());
	}

	public void MarkLevelFin()
	{
		UPerfSightHelper.MarkLevelFin();
	}

	public void MarkLevelLoadCompleted()
	{
		UPerfSightHelper.MarkLevelLoadCompleted();
	}

	public void SetUserId(string playerId)
	{
		UPerfSightHelper.SetUserId(playerId);
	}

	public void PostNetworkLatency(int latency, string? customInfo = null, string? ipAddress = null)
	{
		if (IsManagedReportingEnabled)
		{
			UPerfSightHelper.PostNetworkLatency(latency, customInfo, ipAddress);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		PerfSight? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
	}

	private static void OnResetStaticDefaultValue()
	{
		IsGlobalAreaHook = null;
	}

	static PerfSight()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
