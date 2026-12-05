using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Render.Effect.DebugTools;

public class AutoStatEffectDataMgr : IStaticVariableResetter
{
	public int TickId;

	public List<string>? BasePaths;

	private int EffectHandle;

	private float StateTime;

	private EPlayEffectState State;

	private List<EffectStatData>? EffectStats;

	private int EffectPlayTime;

	private string? CurrentEffectPath;

	private bool IsOpenStatTrace;

	private static readonly int EffectMaxPlayTime;

	private static readonly float EffectMaxLoopTime;

	private static readonly float EffectWaitingTime;

	private static Stat? SpawnEffectStat;

	private static Stat? UpdateEffectStat;

	private static AutoStatEffectDataMgr? _Instance;

	private const string EFFECT_PATHS_DA_PATH = "/Game/Aki/Render/RuntimeBP/Effect/Debug/DA_EffectPaths.DA_EffectPaths";

	static AutoStatEffectDataMgr()
	{
		EffectMaxPlayTime = 1;
		EffectMaxLoopTime = 5000f;
		EffectWaitingTime = 1000f;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static AutoStatEffectDataMgr Get()
	{
		if (_Instance == null)
		{
			_Instance = new AutoStatEffectDataMgr();
			SpawnEffectStat = Stat.Create("AutoStatEffectDataMgr:SpawnEffect", "", "");
			UpdateEffectStat = Stat.Create("AutoStatEffectDataMgr:UpdateEffect", "", "");
		}
		return _Instance;
	}

	public static double GetMicrosecond()
	{
		if (Platform.Instance.IsWindowsPlatform())
		{
			return KuroTime.GetCycles64() * 0.1;
		}
		return KuroTime.GetCycles64();
	}

	private AutoStatEffectDataMgr()
	{
		TickId = -1;
	}

	private void Reset()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[AutoStatEffectDataMgr.Reset]", immediately: false);
			EffectHandle = 0;
		}
		EffectStats = new List<EffectStatData>();
		StateTime = 0f;
		State = EPlayEffectState.Waiting;
		EffectPlayTime = 0;
		IsOpenStatTrace = false;
		CurrentEffectPath = null;
		EffectGlobal.Instance.AllowEffectInPool = false;
		EffectGlobal.Instance.AllowEffectOutPool = false;
	}

	public void Play(int inStartIndex = 0, int inEndIndex = -1)
	{
		Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "shipping 包或test 包", default(ReadOnlySpan<(string, object)>));
	}

	public void PlayWithTrace()
	{
		Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "shipping 包或test 包", default(ReadOnlySpan<(string, object)>));
	}

	private void Tick(float delayTime)
	{
		UpdateState(delayTime);
	}

	private void UpdateState(float deltaMillionSeconds)
	{
		StateTime += deltaMillionSeconds;
		switch (State)
		{
		case EPlayEffectState.Playing:
			if (!EffectSystem.Instance.IsValid(EffectHandle) || StateTime >= EffectMaxLoopTime)
			{
				StopCurrent();
				ChangeState(EPlayEffectState.Waiting);
			}
			else
			{
				TickCurrent(deltaMillionSeconds);
			}
			break;
		case EPlayEffectState.Waiting:
			if (StateTime >= EffectWaitingTime)
			{
				PlayNext();
				ChangeState(EPlayEffectState.Playing);
				TickCurrent(deltaMillionSeconds);
			}
			break;
		}
	}

	private void ChangeState(EPlayEffectState state)
	{
		State = state;
		StateTime = 0f;
	}

	private void TickCurrent(double deltaMillionSeconds)
	{
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			double num = PerformanceController.Instance.ConsumeTickTime("NiagaraDebugTick");
			EffectStats[EffectStats.Count - 1].UpdateTimeArray.Add(num * 1000.0);
		}
	}

	private void StopCurrent()
	{
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[AutoStatEffectDataMgr.StopCurrent]", immediately: true);
			EffectHandle = 0;
		}
		EffectStats[EffectStats.Count - 1].OnStop(StateTime);
	}

	private void PlayNext()
	{
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		if (BasePaths.Count == 0)
		{
			if (TickId != -1)
			{
				TickSystem.Instance.Remove(TickId);
				TickId = -1;
			}
			List<string> list = new List<string>();
			foreach (EffectStatData effectStat in EffectStats)
			{
				list.Add(effectStat.ToCsv());
			}
			string text = $"{UKismetSystemLibrary.GetProjectSavedDirectory()}Profiling/{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_EffectStats.csv";
			bool value = UKuroStaticLibrary.SaveStringToFile(EffectStatData.CsvHeader + string.Join("\n", list), text, false);
			EffectStats.Clear();
			if (IsOpenStatTrace)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Trace.Stop", (APlayerController)null);
			}
			string text2 = $"[保存特效统计信息:{value}]";
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
			confirmBoxDataNew.SetTextArgs(text2);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			EffectPlayTime++;
			if (CurrentEffectPath == null || EffectPlayTime > EffectMaxPlayTime)
			{
				CurrentEffectPath = BasePaths[BasePaths.Count - 1];
				BasePaths.RemoveAt(BasePaths.Count - 1);
				EffectPlayTime = 1;
			}
			double microsecond = GetMicrosecond();
			EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(((AActor)baseCharacter).D_GetTransform()), CurrentEffectPath, "[AutoStatEffectDataMgr.PlayNext]", null, EEffectType.Scene, (int h) =>
			{
				EffectSystem.Instance.DebugUpdate(h, dDebugUpdate: true);
			});
			if (EffectSystem.Instance.IsValid(EffectHandle))
			{
				double microsecond2 = GetMicrosecond();
				EffectStats.Add(new EffectStatData(CurrentEffectPath, microsecond2 - microsecond));
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		SpawnEffectStat = null;
		UpdateEffectStat = null;
		_Instance = null;
	}

	public static void ResetStaticDefaultValue()
	{
		SpawnEffectStat = null;
		UpdateEffectStat = null;
		_Instance = null;
	}
}
