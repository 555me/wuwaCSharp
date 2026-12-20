using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using AkiClient.Game.Aki.Render.RuntimeBP.RenderData;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Render.DebugDraw;
using UnrealEngine;

namespace CSharpScript.Game.Render;

[Model(0)]
public class RenderModuleModel : ModelBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__56_0;

		public static TTimerAction _003C_003E9__58_0;

		public static TTimerAction _003C_003E9__59_0;

		public static TTimerAction _003C_003E9__60_0;

		internal void _003COnCompleteTeleport_003Eb__56_0(float _)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.ResumeSomeWeatherAfterTeleport((UObject)(object)GlobalData.World);
		}

		internal void _003COnEnterOrExitUltraSkill_003Eb__58_0(float _)
		{
			Global.BaseCharacter?.CharRenderingComponent?.RefreshMaterialController();
		}

		internal void _003COnSequenceCameraStatus_003Eb__59_0(float _)
		{
			Global.BaseCharacter?.CharRenderingComponent?.RefreshMaterialController();
		}

		internal void _003CCameraModeChanged_003Eb__60_0(float _)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.DisableGlobalGITransition 0", (APlayerController)null);
		}
	}

	private List<IRenderModuleTickableObject> TickableObjects = new List<IRenderModuleTickableObject>();

	private Dictionary<CharRenderingComponent, CharRenderShell> AllRenderShell = new Dictionary<CharRenderingComponent, CharRenderShell>();

	private Dictionary<string, WuYinQuBattleActor> AllWuYinQuBattleActors = new Dictionary<string, WuYinQuBattleActor>();

	private string? CurrentBattleKey;

	private EWuYinQuState CurrentBattleState = EWuYinQuState.EWuYinQuState_MAX;

	private EWuYinQuState CurrentInputBattleState = EWuYinQuState.EWuYinQuState_MAX;

	private bool IsIdleClearAtmosphere;

	private bool InstantTransition;

	private UMaterialParameterCollection? MpcForGameplay;

	private readonly FName mpcForGameplayNameBurstTime = new FName("BurstTime");

	private readonly int UltraSkillCounterMax = 16;

	private float UltraSkillCounter = -16f;

	private bool IsInUltraSkill;

	private int BattleRefCount;

	private bool ForceTickCharRenderShellInternal;

	private bool WasEffectPostProcessDisabled;

	private readonly HashSet<string> TempDependenciesNotMatchDataLayerSet = new HashSet<string>();

	private readonly HashSet<string> DependenciesNotMatchDataLayerSet = new HashSet<string>();

	private static RenderModuleModel? _Instance;

	public bool ForceTickCharRenderShell => ForceTickCharRenderShellInternal;

	public static RenderModuleModel Instance => _Instance;

	public EWuYinQuState GetCurrentKeyState(string actorKey)
	{
		if (actorKey == CurrentBattleKey)
		{
			return CurrentBattleState;
		}
		return EWuYinQuState.StateIdle;
	}

	public bool GetIdleClearAtmosphere(string actorKey)
	{
		if (actorKey == CurrentBattleKey)
		{
			return IsIdleClearAtmosphere;
		}
		return false;
	}

	public void SetBattleState(string key, EWuYinQuState state, bool instantTransition = false)
	{
		CurrentBattleKey = key;
		CurrentBattleState = state;
		CurrentInputBattleState = state;
		if (CurrentBattleState == EWuYinQuState.Nothing)
		{
			IsIdleClearAtmosphere = true;
			CurrentBattleState = EWuYinQuState.StateIdle;
		}
		else
		{
			IsIdleClearAtmosphere = false;
		}
		InstantTransition = instantTransition;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("key", key);
		buffer[1] = ("state", state);
		instance.Info((ELogModule)78, (ELogAuthor)11, "BOSS战设置战斗状态Inner", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool IsStateInstantTransition()
	{
		return InstantTransition;
	}

	private string GetStateString(EWuYinQuState inputState)
	{
		return inputState switch
		{
			EWuYinQuState.Nothing => "无状态", 
			EWuYinQuState.StateIdle => "静止状态", 
			EWuYinQuState.StateFighting1 => "战斗1阶段", 
			EWuYinQuState.StateFighting2 => "战斗2阶段", 
			EWuYinQuState.StateFighting3 => "战斗3阶段", 
			_ => "错误", 
		};
	}

	public TArray<string> GetWuYinQuBattleDebugInfo()
	{
		TArray<string> val = new TArray<string>();
		List<string> list = new List<string>();
		list.Add(GetCurrentBattleKey() + "," + GetStateString(CurrentInputBattleState));
		foreach (WuYinQuBattleActor value in AllWuYinQuBattleActors.Values)
		{
			if (((UnrealObject)value).IsValid())
			{
				string item = value.GetKey() + "," + GetStateString(value.GetCurrentBattleState());
				list.Add(item);
			}
		}
		WorldGlobal.ToUeStringArray(list, val);
		return val;
	}

	public EWuYinQuState GetBattleState(string key)
	{
		if (CurrentBattleKey == key)
		{
			return CurrentBattleState;
		}
		return EWuYinQuState.StateIdle;
	}

	public string? GetCurrentBattleKey()
	{
		return CurrentBattleKey;
	}

	public void AddBattleReference(FVectorDouble location)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BattleRefCount++;
		if (BattleRefCount > 0)
		{
			SetStreamingSourceState(location, isEnable: true);
		}
	}

	public float GetSnowIntensity()
	{
		return RenderDataManager.Instance?.GetSnowIntensity() ?? 0f;
	}

	public float GetRainIntensity()
	{
		return RenderDataManager.Instance?.GetRainIntensity() ?? 0f;
	}

	public void DecBattleReference()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BattleRefCount--;
		if (BattleRefCount <= 0)
		{
			SetStreamingSourceState(new FVectorDouble(0.0, 0.0, 0.0), isEnable: false);
		}
	}

	public void SetStreamingSourceState(FVectorDouble location, bool isEnable)
	{
	}

	public WuYinQuBattleActor? GetWuYinQuBattleActorByName(string name)
	{
		if (AllWuYinQuBattleActors.TryGetValue(name, out WuYinQuBattleActor value))
		{
			return value;
		}
		return null;
	}

	public bool AddWuYinQuBattleActor(WuYinQuBattleActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, "无音区actor添加失败1", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		string key = actor.GetKey();
		if (actor.IsInitialize())
		{
			return false;
		}
		if (GetWuYinQuBattleActorByName(key) != null)
		{
			return false;
		}
		if (actor.Init())
		{
			AllWuYinQuBattleActors[key] = actor;
			return true;
		}
		return false;
	}

	public bool RemoveWuYinQuBattleActor(WuYinQuBattleActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, "无音区actor移除失败1", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		string key = actor.GetKey();
		if (AllWuYinQuBattleActors.Remove(key))
		{
			return true;
		}
		return false;
	}

	public void AddTickableObject(IRenderModuleTickableObject obj)
	{
		if (TickableObjects.IndexOf(obj) < 0)
		{
			TickableObjects.Add(obj);
		}
	}

	public void RemoveTickableObject(IRenderModuleTickableObject obj)
	{
		int num = TickableObjects.IndexOf(obj);
		if (num >= 0)
		{
			if (TickableObjects.Count <= 2)
			{
				TickableObjects.RemoveAt(num);
				return;
			}
			List<IRenderModuleTickableObject> tickableObjects = TickableObjects;
			List<IRenderModuleTickableObject> tickableObjects2 = TickableObjects;
			tickableObjects[num] = tickableObjects2[tickableObjects2.Count - 1];
			TickableObjects.RemoveAt(TickableObjects.Count - 1);
		}
	}

	public void UpdateHighSpeedRenderBudget(bool active)
	{
		foreach (CharRenderShell value in AllRenderShell.Values)
		{
			value.SetHighSpeedBudget(active);
		}
	}

	public void AddCharRenderShell(CharRenderingComponent charRenderingComponent)
	{
		CharRenderShell charRenderShell = new CharRenderShell();
		charRenderShell.Init(charRenderingComponent);
		AllRenderShell[charRenderingComponent] = charRenderShell;
	}

	public bool RemoveCharRenderShell(CharRenderingComponent charRenderingComponent)
	{
		AllRenderShell.GetValueOrDefault(charRenderingComponent)?.Clear();
		return AllRenderShell.Remove(charRenderingComponent);
	}

	private void OnSetGamePaused(bool isPaused)
	{
		if (!isPaused && ForceTickCharRenderShellInternal)
		{
			Log.Instance.Warn((ELogModule)24, (ELogAuthor)37, "退出真时停时仍然开启CharRenderShell的强制Tick", default(ReadOnlySpan<(string, object)>));
			DisableForceTickCharRenderShell("RenderModuleModel OnSetGamePaused");
		}
	}

	private void OnWorldDone()
	{
		RenderDataManager instance = RenderDataManager.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		instance.SetIsPlayerMale(instance2 != null && instance2.GetPlayerGender() == EPlayerGender.Male);
	}

	private void OnBattleStateChanged(bool inBattle)
	{
		UKuroRenderingRuntimeBPPluginBPLibrary.SetCharacterInBattle((UObject)(object)GlobalData.World, inBattle);
	}

	public void DisableForceTickCharRenderShell(string reason)
	{
		Log.Instance.Info((ELogModule)24, (ELogAuthor)37, "关闭CharRenderShell的强制Tick", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		ForceTickCharRenderShellInternal = false;
	}

	public void EnableForceTickCharRenderShell(string reason)
	{
		if (!TickSystem.Instance.IsPaused)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)37, "只有真时停环境下才能开启CharRenderShell的强制Tick", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return;
		}
		Log.Instance.Info((ELogModule)24, (ELogAuthor)37, "开启CharRenderShell的强制Tick", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		ForceTickCharRenderShellInternal = true;
	}

	public void Tick(float delta)
	{
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.001f;
		float num2 = delta * num;
		foreach (IRenderModuleTickableObject tickableObject in TickableObjects)
		{
			try
			{
				tickableObject.Tick(num2);
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "TickableObject Tick执行异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			}
		}
		if (!CharRenderShell.CharRenderShellGameBudgetOptimize || Info.Instance.IsInEditorTick() || ForceTickCharRenderShellInternal)
		{
			foreach (CharRenderShell value in AllRenderShell.Values)
			{
				try
				{
					value.Tick(num2);
				}
				catch (Exception ex2)
				{
					Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "RenderShell Tick执行异常", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
				}
			}
		}
		else if (Info.Instance.IsGameRunning())
		{
			if (!GlobalData.IsUiSceneOpen && !GlobalData.IsUiSceneLoading && !CameraController.Instance.IsSequenceCameraInCinematic())
			{
				PlotModel instance = PlotModel.Instance;
				if (instance == null || !instance.IsInPlot)
				{
					goto IL_01cb;
				}
			}
			foreach (CharRenderShell value2 in AllRenderShell.Values)
			{
				try
				{
					if (value2.IsAlwaysTick)
					{
						value2.Tick(num2);
					}
				}
				catch (Exception ex3)
				{
					Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "RenderShell Tick执行异常", ex3, new ReadOnlySpan<(string, object)>(("error", (object)ex3.Message)));
				}
			}
		}
		goto IL_01cb;
		IL_01cb:
		if (!TickSystem.Instance.IsPaused)
		{
			foreach (WuYinQuBattleActor value3 in AllWuYinQuBattleActors.Values)
			{
				try
				{
					if (!((UnrealObject)value3).IsValid())
					{
						continue;
					}
					string text = ((object)((AKuroWuYinQuActorBase)value3).Key/*cast due to constrained. prefix*/).ToString();
					if (CurrentBattleKey == text)
					{
						if (CurrentBattleState != value3.GetCurrentBattleState())
						{
							value3.ChangeState(CurrentBattleState, IsStateInstantTransition());
						}
					}
					else if (value3.GetCurrentBattleState() != EWuYinQuState.StateIdle)
					{
						value3.ChangeState(EWuYinQuState.StateIdle, IsStateInstantTransition());
					}
					value3.Tick(delta);
				}
				catch (Exception ex4)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("error", ex4.Message);
					buffer[1] = ("object", value3);
					instance2.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "WuYinQuBattleActor 执行异常", ex4, (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		try
		{
			RenderDataManager.Instance.TickForce(delta);
			if (!TickSystem.Instance.IsPaused)
			{
				RenderDataManager.Instance.Tick(delta);
			}
		}
		catch (Exception ex5)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "RenderDataManager Tick执行异常", ex5, new ReadOnlySpan<(string, object)>(("error", (object)ex5.Message)));
		}
		try
		{
			if (!TickSystem.Instance.IsPaused)
			{
				SceneInteractionManager.StaticTick(delta);
			}
		}
		catch (Exception ex6)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "SceneInteractionManager Tick执行异常", ex6, new ReadOnlySpan<(string, object)>(("error", (object)ex6.Message)));
		}
		try
		{
			ItemMaterialManager.Instance.Tick(delta);
		}
		catch (Exception ex7)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "ItemMaterialManager Tick执行异常", ex7, new ReadOnlySpan<(string, object)>(("error", (object)ex7.Message)));
		}
		try
		{
			if (!TickSystem.Instance.IsPaused)
			{
				DebugDrawManager.Tick(delta);
			}
		}
		catch (Exception ex8)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "DebugDrawManager Tick执行异常", ex8, new ReadOnlySpan<(string, object)>(("error", (object)ex8.Message)));
		}
		try
		{
			if (Info.Instance.IsGameRunning() && UltraSkillCounter > (float)(-UltraSkillCounterMax) && UltraSkillCounter < (float)UltraSkillCounterMax)
			{
				UltraSkillCounter += (IsInUltraSkill ? num2 : (0f - num2));
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, MpcForGameplay, mpcForGameplayNameBurstTime, UltraSkillCounter);
			}
		}
		catch (Exception ex9)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "MpcForGameplay设置异常", ex9, new ReadOnlySpan<(string, object)>(("error", (object)ex9.Message)));
		}
	}

	protected override bool OnInit()
	{
		BattleRefCount = 0;
		TickableObjects = new List<IRenderModuleTickableObject>();
		AllRenderShell = new Dictionary<CharRenderingComponent, CharRenderShell>();
		AllWuYinQuBattleActors = new Dictionary<string, WuYinQuBattleActor>();
		CurrentBattleKey = null;
		CurrentBattleState = EWuYinQuState.StateIdle;
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "初始化BOSS战渲染模块", default(ReadOnlySpan<(string, object)>));
		_ = RenderDataManager.Instance;
		_ = EffectManagerBusinessProxy.Instance;
		SceneInteractionManager.Initialize();
		ItemMaterialManager.Instance.Initialize();
		DebugDrawManager.Initialize();
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnStartTeleport);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnCompleteTeleport);
		EventSystem.Instance.Add<bool>(EEventName.OnEnterOrExitUltraSkill, OnEnterOrExitUltraSkill);
		EventSystem.Instance.Add<bool, string>(EEventName.OnSequenceCameraStatus, OnSequenceCameraStatus);
		EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, CameraModeChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/Game/Aki/Render/Shaders/PostProcess/DistortionWave/MPC_ForGamePlay.MPC_ForGamePlay", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? result, string path) =>
		{
			MpcForGameplay = result;
		}), 100, "js_undefined");
		return true;
	}

	protected override bool OnClear()
	{
		DoClear();
		TickableObjects = new List<IRenderModuleTickableObject>();
		AllRenderShell = new Dictionary<CharRenderingComponent, CharRenderShell>();
		AllWuYinQuBattleActors = new Dictionary<string, WuYinQuBattleActor>();
		CurrentBattleKey = null;
		CurrentBattleState = EWuYinQuState.StateIdle;
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "清理BOSS战渲染模块", default(ReadOnlySpan<(string, object)>));
		RenderDataManager.Instance.Destroy();
		DebugDrawManager.Destroy();
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnStartTeleport);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnCompleteTeleport);
		EventSystem.Instance.Remove<bool>(EEventName.OnEnterOrExitUltraSkill, OnEnterOrExitUltraSkill);
		EventSystem.Instance.Remove<bool, string>(EEventName.OnSequenceCameraStatus, OnSequenceCameraStatus);
		EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, CameraModeChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		TempDependenciesNotMatchDataLayerSet.Clear();
		foreach (string item in DependenciesNotMatchDataLayerSet)
		{
			TempDependenciesNotMatchDataLayerSet.Add(item);
		}
		DependenciesNotMatchDataLayerSet.Clear();
		DoClear();
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "BOSS战渲染模块离开关卡", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	private void DoClear()
	{
		TickableObjects = new List<IRenderModuleTickableObject>();
		AllRenderShell = new Dictionary<CharRenderingComponent, CharRenderShell>();
		AllWuYinQuBattleActors = new Dictionary<string, WuYinQuBattleActor>();
		CurrentBattleKey = null;
		CurrentBattleState = EWuYinQuState.StateIdle;
		BattleRefCount = 0;
	}

	public int EnableGlobalData(ItemMaterialControllerGlobalData globalMaterialData)
	{
		return -1;
	}

	public int EnableActorData(ItemMaterialControllerActorData? actorMaterialData, AActor actor)
	{
		if (actor != null && actorMaterialData != null)
		{
			return ItemMaterialManager.Instance.AddMaterialData(actor, actorMaterialData);
		}
		return -1;
	}

	public void DisableGlobal(int handle)
	{
	}

	public void DisableAllGlobal()
	{
	}

	public void DisableActorData(int handle)
	{
		ItemMaterialManager.Instance.DisableActorData(handle);
	}

	public void DisableAllActorData()
	{
		ItemMaterialManager.Instance.DisableAllActorData();
	}

	public void UpdateItemMaterialParameterCollection(ItemMaterialControllerMPCData_C data)
	{
		ItemMaterialParameterCollectionController.UpdateMaterialParameterCollection(data, RenderDataManager.Instance.GetSceneInteractionMaterialParameterCollection());
	}

	private void OnStartTeleport(bool b)
	{
		UKuroRenderingRuntimeBPPluginBPLibrary.StopSomeWeatherBeforeTeleport((UObject)(object)GlobalData.World);
	}

	private void OnCompleteTeleport(TeleportContext? teleportContext)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		float num = 100f;
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__56_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				UKuroRenderingRuntimeBPPluginBPLibrary.ResumeSomeWeatherAfterTeleport((UObject)(object)GlobalData.World);
			};
			_003C_003Ec._003C_003E9__56_0 = val2;
			val = val2;
		}
		instance.Delay(val, num, (Stat)null, (string)null, true, 1f);
	}

	private void OnEnterOrExitUltraSkill(bool isEnter)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		if (isEnter && !WasEffectPostProcessDisabled)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, true, 4f);
			WasEffectPostProcessDisabled = true;
			Log.Instance.Info((ELogModule)24, (ELogAuthor)26, "进入大招禁用特效后处理", default(ReadOnlySpan<(string, object)>));
		}
		if (!isEnter && WasEffectPostProcessDisabled)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, false, 1f);
			WasEffectPostProcessDisabled = false;
			Log.Instance.Info((ELogModule)24, (ELogAuthor)26, "退出大招启用特效后处理", default(ReadOnlySpan<(string, object)>));
		}
		if (!isEnter)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003Ec._003C_003E9__58_0;
			if (val == null)
			{
				TTimerAction val2 = (float _) =>
				{
					Global.BaseCharacter?.CharRenderingComponent?.RefreshMaterialController();
				};
				_003C_003Ec._003C_003E9__58_0 = val2;
				val = val2;
			}
			instance.Next(val, (Stat)null, (string)null);
		}
		IsInUltraSkill = isEnter;
		UltraSkillCounter = 0f;
	}

	private void OnSequenceCameraStatus(bool isEnter, string cameraName)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		if (cameraName != "MainCamera")
		{
			return;
		}
		if (!isEnter && WasEffectPostProcessDisabled)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, false, 1f);
			WasEffectPostProcessDisabled = false;
			Log.Instance.Info((ELogModule)24, (ELogAuthor)26, "退出镜头启用特效后处理", default(ReadOnlySpan<(string, object)>));
		}
		if (isEnter)
		{
			return;
		}
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__59_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				Global.BaseCharacter?.CharRenderingComponent?.RefreshMaterialController();
			};
			_003C_003Ec._003C_003E9__59_0 = val2;
			val = val2;
		}
		instance.Next(val, (Stat)null, (string)null);
	}

	private void CameraModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		if (cameraName != "MainCamera")
		{
			return;
		}
		if (newMode == ECustomCameraMode.Widget)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.DisableGlobalGITransition 1", (APlayerController)null);
		}
		else
		{
			if (oldMode != ECustomCameraMode.Widget)
			{
				return;
			}
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003Ec._003C_003E9__60_0;
			if (val == null)
			{
				TTimerAction val2 = (float _) =>
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.DisableGlobalGITransition 0", (APlayerController)null);
				};
				_003C_003Ec._003C_003E9__60_0 = val2;
				val = val2;
			}
			instance.Delay(val, 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void AddDependenciesNotMatchDataLayer(string path)
	{
		Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "DependenciesNotMatchDataLayerSet添加DataLayer", new ReadOnlySpan<(string, object)>(("path", (object)path)));
		DependenciesNotMatchDataLayerSet.Add(path);
	}

	public bool IsDependenciesNotMatchDataLayer(string path)
	{
		return DependenciesNotMatchDataLayerSet.Contains(path);
	}

	public void RemoveDependenciesNotMatchDataLayer(string path)
	{
		Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "DependenciesNotMatchDataLayerSet移除DataLayer", new ReadOnlySpan<(string, object)>(("path", (object)path)));
		DependenciesNotMatchDataLayerSet.Remove(path);
	}

	public void FlushTempDependenciesNotMatchDataLayers()
	{
		foreach (string item in TempDependenciesNotMatchDataLayerSet)
		{
			DependenciesNotMatchDataLayerSet.Add(item);
		}
	}

	public static RenderModuleModel GetOrCreateInstance()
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
		_Instance = new RenderModuleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RenderModuleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RenderModuleModel()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
	}
}
