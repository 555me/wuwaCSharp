using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Render;

[Controller(0)]
public class RenderModuleController : ControllerBase
{
	private readonly Dictionary<string, HashSet<string>> hardCodeDataLayerDependencies = new Dictionary<string, HashSet<string>>
	{
		{
			"DataLayerRuntime_DLTask_30FGL03",
			new HashSet<string> { "DataLayerRuntime_DLTask_30FGL02" }
		},
		{
			"DataLayerRuntime_DLTask_30FGL04",
			new HashSet<string> { "DataLayerRuntime_DLTask_30FGL02" }
		},
		{
			"DataLayerRuntime_DLTask_30FGL05",
			new HashSet<string> { "DataLayerRuntime_DLTask_30FGL02" }
		}
	};

	private readonly Dictionary<string, HashSet<string>> hardCodeReversedDataLayerDependencies = new Dictionary<string, HashSet<string>> { 
	{
		"DataLayerRuntime_DLTask_30FGL02",
		new HashSet<string> { "DataLayerRuntime_DLTask_30FGL03", "DataLayerRuntime_DLTask_30FGL04", "DataLayerRuntime_DLTask_30FGL05" }
	} };

	private bool Inited;

	private const bool TickInPrePhysics = false;

	public List<WuYinQuBattleActor>? WaitingForAddWuYinQuBattleActors;

	public bool IsGamePaused;

	public float GlobalTimeDilation = 1f;

	public bool DebugNewUiSceneWorkflow = true;

	public Nullable DebugUiSceneLoadOffset;

	public Nullable UiSceneOffsetTransform;

	public bool DebugStartShowingUiSceneRendering;

	public bool DebugInUiSceneRendering;

	public bool IsDynamicOffset;

	private FVectorDouble KuroUiSceneLoadOffset = new FVectorDouble(150000.0, 150000.0, 150000.0);

	private static RenderModuleController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static RenderModuleController Instance => _Instance;

	public Nullable GetKuroCurrentUiSceneTransform()
	{
		return UiSceneOffsetTransform;
	}

	public FVectorDouble GetKuroUiSceneLoadOffset()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (IsDynamicOffset)
		{
			AActor myRoleTriggerOrUndefined = RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined();
			if (myRoleTriggerOrUndefined != null && ((UnrealObject)myRoleTriggerOrUndefined).IsValid())
			{
				FVectorDouble result = myRoleTriggerOrUndefined.D_K2_GetActorLocation();
				result.Z += 50000.0;
				return result;
			}
		}
		return KuroUiSceneLoadOffset;
	}

	public void SetKuroUiSceneLoadOffset(FVectorDouble offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		KuroUiSceneLoadOffset = offset;
	}

	public void ResetKuroUiSceneLoadOffset()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		KuroUiSceneLoadOffset = new FVectorDouble(150000.0, 150000.0, 150000.0);
	}

	private bool CheckDataLayerDependenciesMatch(string dataLayerName)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		hardCodeDataLayerDependencies.TryGetValue(dataLayerName, out HashSet<string> value);
		bool flag = true;
		if (value != null && value.Count > 0)
		{
			foreach (string item in value)
			{
				flag = flag && UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldPartitionDataLayerEnable((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(item) ?? FName.NAME_None);
				if (!flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public void SetWorldPartitionDataLayerState(string dataLayerName, bool isEnable, bool bKeepLoadIfDisable = false)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (isEnable && !CheckDataLayerDependenciesMatch(dataLayerName))
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "[SetWorldPartitionDataLayerState]激活DataLayer前，发现依赖不满足，停止激活DataLayer，并加进DependenciesNotMatchDataLayerSet中", new ReadOnlySpan<(string, object)>(("dataLayerName", (object)dataLayerName)));
			RenderModuleModel.Instance.AddDependenciesNotMatchDataLayer(dataLayerName);
			return;
		}
		if (ModelManager.Instance.IsInit && RenderModuleModel.Instance.IsDependenciesNotMatchDataLayer(dataLayerName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dataLayerName", dataLayerName);
			buffer[1] = ("isEnable", isEnable);
			instance.Info((ELogModule)83, (ELogAuthor)40, "[SetWorldPartitionDataLayerState]激活/停用DataLayer时，发现其在DependenciesNotMatchDataLayerSet中，移除", (ReadOnlySpan<(string, object)>)buffer);
			RenderModuleModel.Instance.RemoveDependenciesNotMatchDataLayer(dataLayerName);
		}
		EDataLayerState val = (EDataLayerState)(isEnable ? 2 : (bKeepLoadIfDisable ? 1 : 0));
		UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState2((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(dataLayerName) ?? FName.NAME_None, val);
		AfterSetWorldPartitionDataLayerState(dataLayerName, isEnable, bKeepLoadIfDisable);
		EventSystem.Instance.Emit(EEventName.WorldPartitionDataLayerStateUpdated);
	}

	private void AfterSetWorldPartitionDataLayerState(string dataLayerName, bool isEnable, bool bKeepLoadIfDisable)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		EDataLayerState val = (EDataLayerState)(isEnable ? 2 : (bKeepLoadIfDisable ? 1 : 0));
		hardCodeReversedDataLayerDependencies.TryGetValue(dataLayerName, out HashSet<string> value);
		if (isEnable)
		{
			if (value == null || value.Count == 0)
			{
				return;
			}
			{
				foreach (string item in value)
				{
					if (ModelManager.Instance.IsInit && RenderModuleModel.Instance.IsDependenciesNotMatchDataLayer(item) && CheckDataLayerDependenciesMatch(item))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("dataLayerName", dataLayerName);
						buffer[1] = ("relatedDataLayer", item);
						instance.Info((ELogModule)83, (ELogAuthor)40, "[SetWorldPartitionDataLayerState]激活DataLayer后，发现有本该激活的RelatedDataLayer依赖都已满足，激活relatedDataLayer", (ReadOnlySpan<(string, object)>)buffer);
						RenderModuleModel.Instance.RemoveDependenciesNotMatchDataLayer(item);
						UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState2((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(item) ?? FName.NAME_None, val);
					}
				}
				return;
			}
		}
		if (value == null || value.Count == 0)
		{
			return;
		}
		foreach (string item2 in value)
		{
			if (UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldPartitionDataLayerEnable((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(item2) ?? FName.NAME_None))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("dataLayerName", dataLayerName);
				buffer2[1] = ("relatedDataLayer", item2);
				instance2.Info((ELogModule)83, (ELogAuthor)40, "[SetWorldPartitionDataLayerState]停用DataLayer后，发现有已激活的RelatedDataLayer依赖当前DataLayer，停用RelatedDataLayer", (ReadOnlySpan<(string, object)>)buffer2);
				if (ModelManager.Instance.IsInit)
				{
					RenderModuleModel.Instance.AddDependenciesNotMatchDataLayer(item2);
				}
				UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState2((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(item2) ?? FName.NAME_None, val);
			}
		}
	}

	public bool IsWorldPartitionDataLayerEnable(string dataLayerName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldPartitionDataLayerEnable((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName(dataLayerName) ?? FName.NAME_None))
		{
			if (ModelManager.Instance.IsInit)
			{
				return RenderModuleModel.Instance.IsDependenciesNotMatchDataLayer(dataLayerName);
			}
			return false;
		}
		return true;
	}

	public void AddBattleReference(FVectorDouble location)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		RenderModuleModel.Instance.AddBattleReference(location);
	}

	public void DecBattleReference()
	{
		RenderModuleModel.Instance.DecBattleReference();
	}

	public EWuYinQuState GetCurrentKeyState(string actorKey)
	{
		return RenderModuleModel.Instance.GetCurrentKeyState(actorKey);
	}

	public bool GetIdleClearAtmosphere(string actorKey)
	{
		return RenderModuleModel.Instance.GetIdleClearAtmosphere(actorKey);
	}

	public void SetBattleState(string key, EWuYinQuState state, bool instantTransition = false)
	{
		if (ModelManager.Instance.IsInit)
		{
			RenderModuleModel.Instance.SetBattleState(key, state, instantTransition);
		}
	}

	public TArray<string> GetWuYinQuBattleDebugInfo()
	{
		return RenderModuleModel.Instance.GetWuYinQuBattleDebugInfo();
	}

	public EWuYinQuState GetBattleState(string key)
	{
		return RenderModuleModel.Instance.GetBattleState(key);
	}

	public string? GetCurrentBattleKey()
	{
		return RenderModuleModel.Instance.GetCurrentBattleKey();
	}

	public void AddWuYinQuBattleActorWaiting(WuYinQuBattleActor actor)
	{
		if (WaitingForAddWuYinQuBattleActors == null)
		{
			WaitingForAddWuYinQuBattleActors = new List<WuYinQuBattleActor>();
		}
		WaitingForAddWuYinQuBattleActors.Add(actor);
	}

	public bool AddWuYinQuBattleActor(WuYinQuBattleActor actor)
	{
		if (ModelManager.Instance.IsInit)
		{
			return RenderModuleModel.Instance.AddWuYinQuBattleActor(actor);
		}
		return false;
	}

	public bool RemoveWuYinQuBattleActor(WuYinQuBattleActor actor)
	{
		if (ModelManager.Instance.IsInit)
		{
			return RenderModuleModel.Instance.RemoveWuYinQuBattleActor(actor);
		}
		return false;
	}

	public void AddTickableObject(IRenderModuleTickableObject obj)
	{
		RenderModuleModel.Instance.AddTickableObject(obj);
	}

	public void RemoveTickableObject(IRenderModuleTickableObject obj)
	{
		if (ModelManager.Instance.IsInit)
		{
			RenderModuleModel.Instance.RemoveTickableObject(obj);
		}
	}

	public void AddCharRenderShell(CharRenderingComponent charRenderingComponent)
	{
		RenderModuleModel.Instance.AddCharRenderShell(charRenderingComponent);
	}

	public bool RemoveCharRenderShell(CharRenderingComponent charRenderingComponent)
	{
		if (ModelManager.Instance.IsInit)
		{
			return RenderModuleModel.Instance.RemoveCharRenderShell(charRenderingComponent);
		}
		return false;
	}

	public int GetRainIntensity()
	{
		return (int)RenderModuleModel.Instance.GetRainIntensity();
	}

	public int GetSnowIntensity()
	{
		return (int)RenderModuleModel.Instance.GetSnowIntensity();
	}

	public bool IsRuntime()
	{
		return Inited;
	}

	protected override bool OnInit()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		RenderStats.Init();
		DebugUiSceneLoadOffset = new FVectorDouble();
		UiSceneOffsetTransform = new FTransformDouble();
		Inited = true;
		EventSystem.Instance.Add<int>(EEventName.OnBossFight, OnBossFight);
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, BattleStateChanged);
		TickSystem.Instance.Add((Action<float>)DoTick, "RenderModuleController", (ETickingGroup)3, true, 0, false);
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.UseUnloadCache false", (APlayerController)null);
		}
		return true;
	}

	private void OnBossFight(int entityId)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.GlobalGIRenderQuality 1", (APlayerController)null);
	}

	private void BattleStateChanged(bool isGameInBattle)
	{
		if (!isGameInBattle)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.GlobalGIRenderQuality 0", (APlayerController)null);
		}
	}

	protected override bool OnClear()
	{
		Inited = false;
		EventSystem.Instance.Remove<int>(EEventName.OnBossFight, OnBossFight);
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, BattleStateChanged);
		return true;
	}

	protected override void OnTick(float delta)
	{
	}

	private void DoTick(float delta)
	{
		if (!Inited)
		{
			return;
		}
		IsGamePaused = MathUtils.Instance.IsNearlyEqual((double)GlobalTimeDilation, 0.0, (double?)null);
		if (WaitingForAddWuYinQuBattleActors != null && WaitingForAddWuYinQuBattleActors.Count != 0)
		{
			foreach (WuYinQuBattleActor waitingForAddWuYinQuBattleActor in WaitingForAddWuYinQuBattleActors)
			{
				AddWuYinQuBattleActor(waitingForAddWuYinQuBattleActor);
			}
			WaitingForAddWuYinQuBattleActors = new List<WuYinQuBattleActor>();
		}
		RenderModuleModel.Instance.Tick(delta);
	}

	public static RenderModuleController GetOrCreateInstance()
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
		_Instance = new RenderModuleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RenderModuleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RenderModuleController()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
	}
}
