using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;

[TickController(0)]
public class KuroPerformanceController : ControllerBase
{
	private const bool BOOST_SWITCH = true;

	private const float GAP_TIME = 1000f;

	private const int SERVICE_CODE = 79;

	public bool IsEnable = true;

	private float TimeCount;

	private int PerformanceCount;

	private readonly Dictionary<int, string> PerformanceMap = new Dictionary<int, string>();

	private int BattleHandle;

	private int PerformanceLimitModeHandle;

	private const bool DebugLogEnabled = false;

	private FGetTickedPerformanceReportAndAdviceDelegate? ReportDelegate;

	private static KuroPerformanceController? _Instance;

	public static KuroPerformanceController Instance => _Instance;

	protected override bool OnInit()
	{
		IsEnable = UKuroPerformanceBPLibrary.IsPerformanceAdaptiveInitialize();
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "KuroPerformanceController.OnInit", new ReadOnlySpan<(string, object)>(("IsEnable", (object)IsEnable)));
		if (!IsEnable)
		{
			return true;
		}
		string currentActivePerformanceAdaptiveModuleName = UKuroPerformanceBPLibrary.GetCurrentActivePerformanceAdaptiveModuleName();
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "KuroPerformanceController.OnInit", new ReadOnlySpan<(string, object)>(("name", (object)currentActivePerformanceAdaptiveModuleName)));
		UKuroPerformanceBPLibrary.StartService(79);
		UKuroPerformanceBPLibrary.InitGameConfigFPS(GameSettingsDeviceRender.Instance.FrameRate);
		UKuroPerformanceBPLibrary.InitGameConfigSceneTransition(false);
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)3, (Action)ApplicationHasEnteredForeground);
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)2, (Action)ApplicationWillEnterBackground);
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		EventSystem.Instance.Add<int>(EEventName.SettingFrameRateChanged, OnSettingFrameRateChanged);
		EventSystem.Instance.Add<bool, bool>(EEventName.ChangePerformanceLimitMode, OnPerformanceLimitModeChanged);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		return true;
	}

	private void ApplicationHasEnteredForeground()
	{
		bool flag = UKuroPerformanceBPLibrary.SetForeground(true);
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "ApplicationHasEnteredForeground设置前台", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
	}

	private void ApplicationWillEnterBackground()
	{
		bool flag = UKuroPerformanceBPLibrary.SetForeground(false);
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "ApplicationWillEnterBackground取消设置前台", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
	}

	protected override bool OnClear()
	{
		if (!IsEnable)
		{
			return true;
		}
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)3, (Action)ApplicationHasEnteredForeground);
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)2, (Action)ApplicationWillEnterBackground);
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.SettingFrameRateChanged, (Delegate)new Action<int>(OnSettingFrameRateChanged));
		EventSystem.Instance.Remove(EEventName.ChangePerformanceLimitMode, (Delegate)new Action<bool, bool>(OnPerformanceLimitModeChanged));
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		ReportDelegate = null;
		UKuroPerformanceBPLibrary.StopService(79);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (IsEnable)
		{
			TimeCount += delta;
			if (TimeCount > 1000f)
			{
				TimeCount = 0f;
				TickPerformanceAdaptive();
			}
		}
	}

	private void OnBattleStateChanged(bool bStart)
	{
		if (bStart)
		{
			BattleHandle = Open("Battle");
		}
		else
		{
			Close(BattleHandle);
		}
	}

	private void OnSettingFrameRateChanged(int frameRate)
	{
		if (PerformanceMap.Count > 0)
		{
			UKuroPerformanceBPLibrary.SetTargetFPS(frameRate, 0);
		}
		UKuroPerformanceBPLibrary.UpdateGameConfigFPS(frameRate);
	}

	private void OnPerformanceLimitModeChanged(bool isPerformanceLimitMode, bool forceDisable)
	{
		if (isPerformanceLimitMode && !forceDisable)
		{
			PerformanceLimitModeHandle = Open("PerformanceLimitMode");
		}
		else
		{
			Close(PerformanceLimitModeHandle);
		}
	}

	private void OnTeleportStart(bool _)
	{
		bool flag = UKuroPerformanceBPLibrary.UpdateGameConfigSceneTransition(true);
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "KuroPerformanceController.OnTeleportStart", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
	}

	private void OnTeleportComplete(TeleportContext? _)
	{
		bool flag = UKuroPerformanceBPLibrary.UpdateGameConfigSceneTransition(false);
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "KuroPerformanceController.OnTeleportComplete", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
	}

	public int Open(string reason)
	{
		int num = ++PerformanceCount;
		PerformanceMap[num] = reason;
		if (PerformanceMap.Count > 1)
		{
			return num;
		}
		UKuroPerformanceBPLibrary.SetTargetFPS(GameSettingsDeviceRender.Instance.FrameRate, 0);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Reason", reason);
		buffer[1] = ("Handle", num);
		instance.Info((ELogModule)153, (ELogAuthor)29, "KuroPerformanceController.Open", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	public void Close(int handle)
	{
		if (!PerformanceMap.TryGetValue(handle, out string value))
		{
			Log.Instance.Error((ELogModule)153, (ELogAuthor)29, "性能模式句柄不存在", new ReadOnlySpan<(string, object)>(("Handle", (object)handle)));
			return;
		}
		PerformanceMap.Remove(handle);
		if (PerformanceMap.Count <= 0)
		{
			UKuroPerformanceBPLibrary.SetTargetFPS(0, 0);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", value);
			buffer[1] = ("Handle", handle);
			instance.Info((ELogModule)153, (ELogAuthor)29, "KuroPerformanceController.Close", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void TickPerformanceAdaptive()
	{
		_ = PerformanceMap.Count;
		_ = 0;
	}

	private void OnGetTickedPerformanceReportAndAdvice(FKuroPerformanceReport performanceReport)
	{
	}

	public static KuroPerformanceController GetOrCreateInstance()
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
		_Instance = new KuroPerformanceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroPerformanceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
