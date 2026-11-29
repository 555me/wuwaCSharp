using System;
using System.Collections.Generic;
using CSharpScript.Core.Extension;
using CSharpScript.Core.Framework;
using CSharpScript.Game.GameSettings;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Game.Module.KuroAutoCool;

[TickController(0)]
public class KuroAutoCoolController : ControllerBase
{
	private const int CHECK_TIME = 10000;

	private const bool DebugLogEnabled = true;

	private const int CpuTemperatureThreshold = 65;

	private const int FpsThreshold = 50;

	private int CheckCount;

	private bool IsAutoCoolState;

	private const int ResolutionThreshold = 1;

	private const int NiagaraThreshold = 1;

	private const int ImageDetailThreshold = 1;

	private const int VolumeLightThreshold = 0;

	private const int NpcDensityThreshold = 1;

	private const int ShadowThreshold = 1;

	public FGetCurrentTemperatureDataDelegate? TemperatureDelegate;

	private List<float> frameTimes = new List<float>();

	private List<int> jankCountHistory = new List<int>();

	private List<float> fpsHistory = new List<float>();

	private long lastJankCheckTime;

	private int consecutiveJankWindows;

	private int consecutiveNoJankWindows;

	private const int jankCheckInterval = 5000;

	private static KuroAutoCoolController? _Instance;

	public static KuroAutoCoolController Instance => _Instance;

	public void SetMaxFrameRate(int fps)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"t.MaxFPS {fps}", (APlayerController)null);
	}

	public int GetMaxFrameRate()
	{
		return (int)UKismetSystemLibrary.GetConsoleVariableFloatValue("t.MaxFPS");
	}

	public int? GetCurrentValue(int handle)
	{
		return GameSettingsManager.Instance.GetCurrentValue((EFunction)handle);
	}

	public void ApplyNiagaraQuality(int value)
	{
		bool flag = GameSettingsDeviceRender.Instance.IsIosAndAndroidHighDevice();
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DisableDistortion {((!((value > 0) & flag)) ? 1 : 0)}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"fx.Niagara.QualityLevel {((value > 0) ? 1 : 0)}", (APlayerController)null);
	}

	public void ApplyMobileResolution(int value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		float num = GameSettingsDeviceRender.Instance.GetMobileResolutionByIndex(value);
		float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.SecondaryScreenPercentage.GameViewport");
		if (GameSettingsDeviceRender.Instance.GetDefaultScreenResolution().Y < 750 && consoleVariableFloatValue < 70f)
		{
			num = Math.Min(num * 1.5f, 100f);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.ScreenPercentage {num}", (APlayerController)null);
	}

	public void ReduceImageQualityAndFrameRate(int currentFps)
	{
		int? num = GetCurrentValue(67);
		int? num2 = GetCurrentValue(55);
		int? num3 = GetCurrentValue(64);
		int? num4 = GetCurrentValue(56);
		int? num5 = GetCurrentValue(54);
		int? num6 = GetCurrentValue(79);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("CurrentFps", currentFps);
		buffer[1] = ("Resolution", num);
		buffer[2] = ("Niagara", num2);
		buffer[3] = ("ImageDetail", num4);
		buffer[4] = ("VolumeLight", num3);
		buffer[5] = ("Shadow", num5);
		buffer[6] = ("NpcDensity", num6);
		instance.Info((ELogModule)24, (ELogAuthor)69, "自动渲染调节触发前", (ReadOnlySpan<(string, object)>)buffer);
		if (currentFps > 55)
		{
			IsAutoCoolState = true;
			SetMaxFrameRate(55);
			currentFps = 55;
			if (num2.HasValue && num2 > 1)
			{
				ApplyNiagaraQuality(1);
				num2 = 1;
			}
			if (num.HasValue && num > 1)
			{
				ApplyMobileResolution(1);
				num = 1;
			}
		}
		else if (currentFps > 50 && currentFps <= 55)
		{
			IsAutoCoolState = true;
			SetMaxFrameRate(50);
			currentFps = 50;
			if (num3.HasValue && num3 > 0)
			{
				GameSettingsUtils.ApplyVolumeLight(0);
				num3 = 0;
			}
			if (num4.HasValue && num4 > 1)
			{
				GameSettingsUtils.ApplyImageDetail(1);
				num4 = 1;
			}
		}
		else if (currentFps > 45 && currentFps <= 50)
		{
			IsAutoCoolState = true;
			SetMaxFrameRate(45);
			currentFps = 45;
			if (num6.HasValue && num6 > 1)
			{
				GameSettingsUtils.ApplyNpcDensity(1);
				num6 = 1;
			}
		}
		else if (currentFps > 40 && currentFps <= 45)
		{
			IsAutoCoolState = true;
			SetMaxFrameRate(40);
			currentFps = 40;
			if (num5.HasValue && num5 > 1)
			{
				GameSettingsUtils.ApplyShadowQuality(1);
				num5 = 1;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
		buffer2[0] = ("CurrentFps", currentFps);
		buffer2[1] = ("Resolution", num);
		buffer2[2] = ("Niagara", num2);
		buffer2[3] = ("ImageDetail", num4);
		buffer2[4] = ("VolumeLight", num3);
		buffer2[5] = ("Shadow", num5);
		buffer2[6] = ("NpcDensity", num6);
		instance2.Info((ELogModule)24, (ELogAuthor)69, "自动渲染调节触发后", (ReadOnlySpan<(string, object)>)buffer2);
	}

	public void RestoreImageQualityAndFrameRate(int currentFps)
	{
		int? currentValue = GetCurrentValue(67);
		int? currentValue2 = GetCurrentValue(55);
		int? currentValue3 = GetCurrentValue(64);
		int? currentValue4 = GetCurrentValue(56);
		int? currentValue5 = GetCurrentValue(54);
		int? currentValue6 = GetCurrentValue(79);
		Log.Instance.Info((ELogModule)24, (ELogAuthor)69, "自动渲染调节恢复前", new ReadOnlySpan<(string, object)>(("CurrentFps", (object)currentFps)));
		if (Platform.Instance.IsMobilePlatform())
		{
			IsAutoCoolState = false;
		}
		int num = currentFps;
		if (currentFps >= 55)
		{
			IsAutoCoolState = false;
			int valueOrDefault = (MenuModel.Instance?.GetDataCacheOrCurValue(EFunction.HIGHESTFPS)).GetValueOrDefault();
			num = GameSettingsDeviceRender.Instance.GetFrameByList(valueOrDefault);
			if (currentValue2.HasValue && currentValue2 > 1)
			{
				ApplyNiagaraQuality(currentValue2.Value);
			}
			if (currentValue.HasValue && currentValue > 1)
			{
				ApplyMobileResolution(currentValue.Value);
			}
		}
		else if (currentFps >= 50 && currentFps < 55)
		{
			num = 55;
			if (currentValue3.HasValue && currentValue3 > 0)
			{
				GameSettingsUtils.ApplyVolumeLight(currentValue3.Value);
			}
			if (currentValue4.HasValue && currentValue4 > 1)
			{
				GameSettingsUtils.ApplyImageDetail(currentValue4.Value);
			}
		}
		else if (currentFps >= 45 && currentFps < 50)
		{
			num = 50;
			if (currentValue6.HasValue && currentValue6 > 1)
			{
				GameSettingsUtils.ApplyNpcDensity(currentValue6.Value);
			}
		}
		else if (currentFps >= 40 && currentFps < 45)
		{
			num = 45;
			if (currentValue5.HasValue && currentValue5 > 1)
			{
				GameSettingsUtils.ApplyShadowQuality(currentValue5.Value);
			}
		}
		SetMaxFrameRate(num);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("MaxFps", num);
		buffer[1] = ("Resolution", currentValue);
		buffer[2] = ("Niagara", currentValue2);
		buffer[3] = ("ImageDetail", currentValue4);
		buffer[4] = ("VolumeLight", currentValue3);
		buffer[5] = ("NpcDensity", currentValue6);
		buffer[6] = ("Shadow", currentValue5);
		instance.Info((ELogModule)24, (ELogAuthor)69, "自动渲染调节恢复后", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnGetTemperatureDataFromMAGT(bool bResult, float currentTemperature, float tempBudget)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("bResult", bResult);
		buffer[1] = ("currentTemperature", currentTemperature);
		buffer[2] = ("tempBudget", tempBudget);
		instance.Info((ELogModule)24, (ELogAuthor)69, "KuroAutoCoolController.temperature", (ReadOnlySpan<(string, object)>)buffer);
		int maxFps = UKuroRenderingRuntimeBPPluginBPLibrary.GetMaxFps();
		if (!bResult || tempBudget <= 5f)
		{
			ReduceImageQualityAndFrameRate(maxFps);
		}
		else if (IsAutoCoolState)
		{
			RestoreImageQualityAndFrameRate(maxFps);
		}
	}

	private void OnGetTemperatureDataFromOthers()
	{
		int cpuTemperature = UKuroRenderingRuntimeBPPluginBPLibrary.GetCpuTemperature();
		Log.Instance.Info((ELogModule)24, (ELogAuthor)69, "当前CPU温度", new ReadOnlySpan<(string, object)>(("CpuTemperature", (object)cpuTemperature)));
		CheckCount = 0;
		int maxFps = UKuroRenderingRuntimeBPPluginBPLibrary.GetMaxFps();
		if (IsAutoCoolState && cpuTemperature < 65)
		{
			RestoreImageQualityAndFrameRate(maxFps);
		}
		else if (cpuTemperature >= 65)
		{
			ReduceImageQualityAndFrameRate(maxFps);
		}
	}

	private void OnAutoAdjustImageQualityPcPlatform(float delta)
	{
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		if (delta <= 0f)
		{
			return;
		}
		float num = 1000f / delta;
		fpsHistory.Add(num);
		frameTimes.Add(delta);
		if (frameTimes.Count > 3)
		{
			frameTimes.RemoveAt(0);
		}
		if (frameTimes.Count == 3)
		{
			float num2 = (frameTimes[0] + frameTimes[1] + frameTimes[2]) / 3f;
			bool flag = delta > num2 * 2f && delta > 84f;
			jankCountHistory.Add(flag ? 1 : 0);
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CurrentFrameTime", delta);
				buffer[1] = ("AvgLast3FrameTime", num2);
				instance.Info((ELogModule)24, (ELogAuthor)93, "检测到Jank帧", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		long num3 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (num3 - lastJankCheckTime < 5000)
		{
			return;
		}
		int num4 = 0;
		foreach (int item in jankCountHistory)
		{
			num4 += item;
		}
		float num5 = 0f;
		foreach (float item2 in fpsHistory)
		{
			num5 += item2;
		}
		float num6 = ((fpsHistory.Count > 0) ? (num5 / (float)fpsHistory.Count) : 0f);
		lastJankCheckTime = num3;
		jankCountHistory.Clear();
		fpsHistory.Clear();
		if (num4 >= 2)
		{
			consecutiveJankWindows++;
			consecutiveNoJankWindows = 0;
		}
		else if (num4 >= 1)
		{
			consecutiveNoJankWindows = 0;
		}
		else
		{
			consecutiveNoJankWindows++;
			consecutiveJankWindows = 0;
		}
		float val = 50f;
		EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		if (recommendQualityLv.HasValue)
		{
			Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(recommendQualityLv.Value);
			if (deviceRenderFeature.HasValue)
			{
				int? valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, int>((IReadOnlyDictionary<EFunction, int>)GameSettingsDeviceRender.Instance.GetOtherChangedValue(deviceRenderFeature.Value), EFunction.HIGHESTFPS);
				if (valueOrNull.HasValue)
				{
					val = GameSettingsDeviceRender.Instance.GetFrameByList(valueOrNull.Value);
				}
			}
		}
		float num7 = Math.Min(val, GetMaxFrameRate()) * 0.9f;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("JankCount", num4);
		buffer2[1] = ("CurrentFrameTime", delta);
		buffer2[2] = ("FpsThreshold", num7);
		buffer2[3] = ("AvgFPS", num6);
		instance2.Info((ELogModule)24, (ELogAuthor)93, "5秒窗口统计", (ReadOnlySpan<(string, object)>)buffer2);
		if (!IsAutoCoolState && (consecutiveJankWindows >= 2 || num6 < num7))
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "触发降画质", default(ReadOnlySpan<(string, object)>));
			ReduceImageQualityAndFrameRate((int)num);
		}
		else if (IsAutoCoolState && (num4 >= 1 || num6 < num7))
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "维持降画质状态", default(ReadOnlySpan<(string, object)>));
		}
		else if (IsAutoCoolState && consecutiveNoJankWindows >= 3 && num6 >= num7)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "恢复升画质", default(ReadOnlySpan<(string, object)>));
			RestoreImageQualityAndFrameRate((int)num);
		}
		CheckCount = 0;
	}

	protected override bool OnInit()
	{
		TemperatureDelegate = DelegateUtils.ToManualReleaseDelegate<FGetCurrentTemperatureDataDelegate>((Delegate)new Action<bool, float, float>(OnGetTemperatureDataFromMAGT));
		IsAutoCoolState = false;
		return true;
	}

	protected override bool OnClear()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, float, float>(OnGetTemperatureDataFromMAGT));
		TemperatureDelegate = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (!(UKuroRenderingRuntimeBPPluginBPLibrary.GetCVarFloat("r.Kuro.AutoCoolEnable") > 0f) || !(UKuroRenderingRuntimeBPPluginBPLibrary.GetCVarFloat("r.Kuro.AutoCoolUIEnable") > 0f))
		{
			return;
		}
		CheckCount += (int)delta;
		if (CheckCount < 10000)
		{
			return;
		}
		if (Platform.Instance.IsMobilePlatform())
		{
			if (KuroPerformanceController.Instance.IsEnable)
			{
				UKuroPerformanceBPLibrary.GetCurrentTemperatureData(ref TemperatureDelegate);
			}
			else
			{
				OnGetTemperatureDataFromOthers();
			}
		}
		else if (Platform.Instance.IsPcPlatform())
		{
			OnAutoAdjustImageQualityPcPlatform(delta);
		}
		CheckCount = 0;
	}

	public static KuroAutoCoolController GetOrCreateInstance()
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
		_Instance = new KuroAutoCoolController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroAutoCoolController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
