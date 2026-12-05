using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnrealEngine;

public class PerformanceController : Singleton
{
	public bool IsInAnyEntitySkillTickTest;

	public bool IsOpenCatchWorldEntity;

	private bool IsEntityTickPerformanceTestInternal;

	private bool IsPlayerTickPerformanceTestInternal;

	private bool IsEntityGpuPerformanceTestInternal;

	private Dictionary<string, double[]>? TickPerformanceMap;

	private Dictionary<int, Dictionary<string, double[]>>? EntityComponentTickDataMap;

	private Dictionary<string, EffectPerformanceRecords>? EffectTickPerformanceMap;

	private Dictionary<string, List<(string, string)>>? TempEffectOutMap;

	private Dictionary<string, string>? TempComponentOutMap;

	private bool InStatisticsMode;

	private Nullable CurSectionName;

	private int TargetEntity = -1;

	private long? FrameCount;

	private Dictionary<string, (long, double, int, bool)>? TickFrameTimeMap;

	private Dictionary<int, string>? MeasureModeStringMap;

	private long? StartFrameCount;

	private static PerformanceController? _instance;

	public bool IsEntityTickPerformanceTest => IsEntityTickPerformanceTestInternal;

	public bool IsEntityPerformanceTest
	{
		get
		{
			if (!IsEntityTickPerformanceTestInternal)
			{
				return IsEntityGpuPerformanceTestInternal;
			}
			return true;
		}
	}

	public bool IsPlayerPerformanceTest => IsPlayerTickPerformanceTestInternal;

	public static PerformanceController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PerformanceController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetEntityTickPerformanceTest(bool isOpen)
	{
		IsEntityTickPerformanceTestInternal = isOpen;
		if (isOpen)
		{
			TickPerformanceMap = new Dictionary<string, double[]>();
			EffectTickPerformanceMap = new Dictionary<string, EffectPerformanceRecords>();
			EntityComponentTickDataMap = new Dictionary<int, Dictionary<string, double[]>>();
			StartFrameCount = UKismetSystemLibrary.GetFrameCount();
		}
		else
		{
			TickPerformanceMap.Clear();
			EffectTickPerformanceMap.Clear();
			EntityComponentTickDataMap.Clear();
			TickPerformanceMap = null;
			EffectTickPerformanceMap = null;
			EntityComponentTickDataMap = null;
		}
	}

	public void SetPlayerTickPerformanceTest(bool isOpen)
	{
		IsPlayerTickPerformanceTestInternal = isOpen;
		if (isOpen)
		{
			TickPerformanceMap = new Dictionary<string, double[]>();
			EffectTickPerformanceMap = new Dictionary<string, EffectPerformanceRecords>();
			EntityComponentTickDataMap = new Dictionary<int, Dictionary<string, double[]>>();
			StartFrameCount = UKismetSystemLibrary.GetFrameCount();
		}
		else
		{
			TickPerformanceMap.Clear();
			EffectTickPerformanceMap.Clear();
			EntityComponentTickDataMap.Clear();
			TickPerformanceMap = null;
			EffectTickPerformanceMap = null;
			EntityComponentTickDataMap = null;
		}
	}

	public void SetEntityGpuPerformanceTest(bool isOpen)
	{
		IsEntityGpuPerformanceTestInternal = isOpen;
	}

	public void CollectPlayerSkeletalTickPerformanceInfo(string key, int entityId, float tickTime, long? bornFrame = null)
	{
		if ((bornFrame.HasValue && bornFrame < StartFrameCount) || !InStatisticsMode || TargetEntity == -1 || TargetEntity != entityId)
		{
			return;
		}
		if (TickFrameTimeMap == null)
		{
			TickFrameTimeMap = new Dictionary<string, (long, double, int, bool)>();
		}
		long frameCount = UKismetSystemLibrary.GetFrameCount();
		if (TickFrameTimeMap.TryGetValue(key, out var value))
		{
			if (frameCount == value.Item1)
			{
				value.Item2 += tickTime;
				TickFrameTimeMap[key] = value;
				return;
			}
			string text = MeasureModeStringMap[1];
			AddStatistics(key + "." + text, EMeasureMode.Tick, value.Item2, value.Item1);
			value.Item1 = frameCount;
			value.Item2 = tickTime;
			TickFrameTimeMap[key] = value;
		}
		else
		{
			TickFrameTimeMap[key] = (frameCount, tickTime, 1, false);
		}
	}

	public void CollectTickPerformanceInfo(string key, bool isTickCount, double tickTime, EMeasureMode measureMode = EMeasureMode.Tick, long? bornFrame = null)
	{
		if (bornFrame.HasValue && bornFrame < StartFrameCount)
		{
			return;
		}
		if (TickPerformanceMap == null)
		{
			TickPerformanceMap = new Dictionary<string, double[]>();
		}
		if (TickPerformanceMap.TryGetValue(key, out double[] value))
		{
			value[0] += (isTickCount ? 1 : 0);
			value[1] += tickTime;
		}
		else
		{
			TickPerformanceMap[key] = new double[2] { 1.0, tickTime };
		}
		if (!InStatisticsMode)
		{
			return;
		}
		if (key.Contains("EntityTick"))
		{
			int num = int.Parse(key.Substring(10));
			if (TargetEntity != -1 && TargetEntity != num)
			{
				return;
			}
		}
		if (TickFrameTimeMap == null)
		{
			TickFrameTimeMap = new Dictionary<string, (long, double, int, bool)>();
		}
		string text = Regex.Replace(key, "\\d", "");
		long frameCount = UKismetSystemLibrary.GetFrameCount();
		(long, double, int, bool) value2;
		if (measureMode == EMeasureMode.Create)
		{
			AddStatistics(text + "." + MeasureModeStringMap[(int)measureMode], measureMode, tickTime, frameCount);
		}
		else if (TickFrameTimeMap.TryGetValue(text, out value2))
		{
			if (frameCount == value2.Item1)
			{
				value2.Item2 += tickTime;
				TickFrameTimeMap[text] = value2;
				return;
			}
			string text2 = MeasureModeStringMap[(int)measureMode];
			AddStatistics(text + "." + text2, measureMode, value2.Item2, value2.Item1);
			value2.Item1 = frameCount;
			value2.Item2 = tickTime;
			TickFrameTimeMap[text] = value2;
			AddStatistics("GameThread.Tick", measureMode, UKuroRenderingRuntimeBPPluginBPLibrary.GetGameThreadTime(), value2.Item1);
		}
		else
		{
			TickFrameTimeMap[text] = (frameCount, tickTime, (int)measureMode, false);
		}
	}

	public double ConsumeTickTime(string key)
	{
		if (!TickPerformanceMap.TryGetValue(key, out double[] value))
		{
			return 0.0;
		}
		double num = value[0];
		double num2 = value[1];
		double result = ((num == 0.0) ? 0.0 : (num2 / num));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("time", num2);
		buffer[1] = ("count", num);
		instance.Warn((ELogModule)4, (ELogAuthor)36, "ConsumeTickTime", buffer);
		TickPerformanceMap.Remove(key);
		return result;
	}

	public void CollectComponentTickPerformanceInfo(int entityId, string componentName, bool isTickCount, float tickTime)
	{
		if (EntityComponentTickDataMap == null)
		{
			EntityComponentTickDataMap = new Dictionary<int, Dictionary<string, double[]>>();
		}
		if (EntityComponentTickDataMap.TryGetValue(entityId, out Dictionary<string, double[]> value))
		{
			if (value.TryGetValue(componentName, out var value2))
			{
				value2[0] += (isTickCount ? 1 : 0);
				value2[1] += tickTime;
			}
			else
			{
				value[componentName] = new double[2] { 1.0, tickTime };
			}
		}
		else
		{
			Dictionary<string, double[]> dictionary = new Dictionary<string, double[]>();
			dictionary[componentName] = new double[2] { 1.0, tickTime };
			EntityComponentTickDataMap[entityId] = dictionary;
		}
		if (!InStatisticsMode || (TargetEntity != -1 && TargetEntity != entityId))
		{
			return;
		}
		if (TickFrameTimeMap == null)
		{
			TickFrameTimeMap = new Dictionary<string, (long, double, int, bool)>();
		}
		string text = "Entity.Tick." + componentName;
		if (TickFrameTimeMap.TryGetValue(text, out var value3))
		{
			long frameCount = UKismetSystemLibrary.GetFrameCount();
			if (frameCount == value3.Item1)
			{
				value3.Item2 += tickTime;
				TickFrameTimeMap[text] = value3;
				return;
			}
			AddStatistics(text, EMeasureMode.Tick, value3.Item2, value3.Item1);
			value3.Item1 = frameCount;
			value3.Item2 = tickTime;
			TickFrameTimeMap[text] = value3;
		}
		else
		{
			long frameCount2 = UKismetSystemLibrary.GetFrameCount();
			TickFrameTimeMap[text] = (frameCount2, tickTime, 1, true);
		}
	}

	public Dictionary<string, string>? ConsumeComponentTickTime(int entityId)
	{
		if (!EntityComponentTickDataMap.TryGetValue(entityId, out Dictionary<string, double[]> value))
		{
			return null;
		}
		if (TempComponentOutMap == null)
		{
			TempComponentOutMap = new Dictionary<string, string>();
		}
		TempComponentOutMap.Clear();
		double num = 0.0;
		foreach (string key in value.Keys)
		{
			double[] array = value[key];
			double num2 = ((array[0] == 0.0) ? 0.0 : (array[1] / array[0]));
			num += array[1];
			TempComponentOutMap[key] = num2.ToString("F3");
		}
		Log.Instance.Warn((ELogModule)4, (ELogAuthor)36, "ConsumeComponentTickTimeMax", ("mm", (object)num));
		value.Clear();
		return TempComponentOutMap;
	}

	public void CollectEffectTickPerformanceInfo(string key, bool isTickCount, double startTime, double endTime, EMeasureMode measureMode, long bornFrame, int? particleCount = null, int? emitterCount = null)
	{
		if (!(bornFrame < StartFrameCount) && MeasureModeStringMap != null)
		{
			if (EffectTickPerformanceMap == null)
			{
				EffectTickPerformanceMap = new Dictionary<string, EffectPerformanceRecords>();
			}
			string text = key[..key.IndexOf('.')];
			EffectTickPerformanceMap.TryGetValue(text, out EffectPerformanceRecords value);
			float num = (float)(endTime - startTime);
			EffectPerformanceStatistics effectPerformanceStatistics = new EffectPerformanceStatistics();
			effectPerformanceStatistics.Frame = UKismetSystemLibrary.GetFrameCount();
			effectPerformanceStatistics.StartTime = startTime;
			effectPerformanceStatistics.EndTime = endTime;
			effectPerformanceStatistics.ParticleCount = particleCount.GetValueOrDefault();
			effectPerformanceStatistics.EmitterCount = emitterCount.GetValueOrDefault();
			effectPerformanceStatistics.Type = MeasureModeStringMap[(int)measureMode];
			if (value == null)
			{
				EffectPerformanceRecords effectPerformanceRecords = new EffectPerformanceRecords();
				effectPerformanceRecords.TickCount = 1;
				effectPerformanceRecords.Duration = num;
				effectPerformanceRecords.Records.Add(effectPerformanceStatistics);
				EffectTickPerformanceMap[text] = effectPerformanceRecords;
			}
			else
			{
				value.TickCount += (isTickCount ? 1 : 0);
				value.Duration += num;
				value.Records.Add(effectPerformanceStatistics);
			}
			if (InStatisticsMode)
			{
				string text2 = MeasureModeStringMap[(int)measureMode];
				AddStatistics("EffectHandle." + text2 + "." + text, measureMode, num);
			}
		}
	}

	public Dictionary<string, List<(string, string)>>? ConsumeEffectTickTime()
	{
		if (EffectTickPerformanceMap == null)
		{
			return null;
		}
		if (TempEffectOutMap == null)
		{
			TempEffectOutMap = new Dictionary<string, List<(string, string)>>();
		}
		TempEffectOutMap.Clear();
		foreach (string key in EffectTickPerformanceMap.Keys)
		{
			EffectPerformanceRecords effectPerformanceRecords = EffectTickPerformanceMap[key];
			float num = ((effectPerformanceRecords.TickCount == 0) ? 0f : (effectPerformanceRecords.Duration / (float)effectPerformanceRecords.TickCount));
			List<(string, string)> list = new List<(string, string)>();
			list.Add(("Score", num.ToString("F3")));
			list.Add(("TickCount", effectPerformanceRecords.TickCount.ToString()));
			list.Add(("Duration", effectPerformanceRecords.Duration.ToString("F3")));
			int num2 = 0;
			foreach (EffectPerformanceStatistics record in effectPerformanceRecords.Records)
			{
				list.Add(($"Frame_{num2}", record.Frame.Value.ToString()));
				list.Add(($"StartTime_{num2}", record.StartTime.ToString("F3")));
				list.Add(($"EndTime_{num2}", record.EndTime.ToString("F3")));
				list.Add(($"ParticleCount_{num2}", record.ParticleCount.ToString()));
				list.Add(($"EmitterCount_{num2}", record.EmitterCount.ToString()));
				list.Add(($"Type_{num2}", record.Type));
				num2++;
			}
			TempEffectOutMap[key] = list;
		}
		EffectTickPerformanceMap.Clear();
		return TempEffectOutMap;
	}

	public void SetStatisticsMode(bool isOpen, int targetEntity, string sectionName = "")
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		InStatisticsMode = isOpen;
		if (isOpen)
		{
			CurSectionName = new FName(sectionName);
			StartFrameCount = UKismetSystemLibrary.GetFrameCount();
			FrameCount = StartFrameCount;
			TargetEntity = targetEntity;
			MeasureModeStringMap = new Dictionary<int, string>();
			MeasureModeStringMap[0] = "Create";
			MeasureModeStringMap[1] = "Tick";
			MeasureModeStringMap[2] = "Other";
			return;
		}
		if (TickFrameTimeMap != null)
		{
			foreach (string key in TickFrameTimeMap.Keys)
			{
				(long, double, int, bool) tuple = TickFrameTimeMap[key];
				string text = MeasureModeStringMap[tuple.Item3];
				AddStatistics(tuple.Item4 ? (key ?? "") : (key + "." + text), (EMeasureMode)tuple.Item3, tuple.Item2, tuple.Item1);
			}
			TickFrameTimeMap.Clear();
			TickFrameTimeMap = null;
		}
		MeasureModeStringMap = null;
		CurSectionName = null;
		TargetEntity = -1;
	}

	private void AddStatistics(string tag, EMeasureMode measureMode, double time, long? frame = null)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (CurSectionName.HasValue)
		{
			long frameCount = UKismetSystemLibrary.GetFrameCount();
			if (frameCount != FrameCount)
			{
				FrameCount = frameCount;
			}
			UPerformanceStatisticsLibrary.AddStatistics(CurSectionName.Value, (int)(frame.HasValue ? frame.Value : frameCount), tag, (int)measureMode, (float)time, "");
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PerformanceController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PerformanceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
