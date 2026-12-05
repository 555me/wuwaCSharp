using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using UnrealEngine;

[TickController(0)]
public class PerfSightController : ControllerBase
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TTimerAction _003C0_003E__PositionCheck;
	}

	private const int BOSS_TYPE = 2;

	private const string EXPLORE_WORLD_TAG = "ExploreWorld";

	private const string AREA_TAG = "Area";

	private TimerHandle? PositionTimer;

	[StaticVariableRuleIgnore]
	public static bool IsEnable;

	private readonly HashSet<int> AggroSet = new HashSet<int>();

	private string? SceneLevelName;

	private string? ActiveLevelName;

	private bool IsBattleViewActive;

	private bool IsLevelLoadCompleted;

	private readonly Stat Stat = Stat.Create("PerfSightController.PostFrame", "", "");

	private static PerfSightController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static PerfSightController Instance => _Instance;

	protected override bool OnInit()
	{
		if (!PerfSight.Instance.IsEnable)
		{
			return true;
		}
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string deviceSaved = LocalStorage.GetDeviceSaved(ELocalStorageDeviceKey.PatchVersion, appVersion);
		string text = appVersion + "_" + deviceSaved;
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "当前母包_热更版本号", new ReadOnlySpan<(string, object)>(("version", (object)text)));
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			PerfSight.Instance.SetPcAppVersion(text);
		}
		else
		{
			if (!Info.Instance.IsMobilePlatform())
			{
				return true;
			}
			PerfSight.Instance.SetVersionIden(text);
		}
		FKuroPerfSightHelper.EnableTimedReport();
		PerfSight.Instance.MarkLevelLoad("BeforeLogin", (int?)null);
		ActiveLevelName = "BeforeLogin";
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "MarkLevelLoad BeforeLogin", default(ReadOnlySpan<(string, object)>));
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		if (PerfSight.Instance.IsEnable)
		{
			PerfSight.Instance.MarkLevelFin();
			OnRemoveEvents();
			RemovePositionTimer();
			ClearAggroSet();
		}
		SceneLevelName = null;
		ActiveLevelName = null;
		IsBattleViewActive = false;
		IsLevelLoadCompleted = false;
		return ((ControllerBase)this).OnClear();
	}

	private void ClearAggroSet()
	{
		if (AggroSet.Count <= 0)
		{
			return;
		}
		foreach (int item in AggroSet)
		{
			AggroChange(item, isStartFight: false);
		}
		AggroSet.Clear();
	}

	private void AddPositionTimer()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		RemovePositionTimer();
		if (PositionTimer == null)
		{
			TimerSystemInstance realTimeInstance = TimerSystem.RealTimeInstance;
			TTimerAction val = _003C_003EO._003C0_003E__PositionCheck;
			if (val == null)
			{
				TTimerAction val2 = PositionCheck;
				_003C_003EO._003C0_003E__PositionCheck = val2;
				val = val2;
			}
			PositionTimer = realTimeInstance.Forever(val, 1000f, 1f, (Stat)null, (string)null, true);
		}
		else
		{
			Log.Instance.Error((ELogModule)153, (ELogAuthor)55, "PerfSightController.PositionTimer,请检查", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void RemovePositionTimer()
	{
		if (PositionTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(PositionTimer);
			PositionTimer = null;
		}
	}

	private static void PositionCheck(float _)
	{
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val != null)
		{
			FKuroPerfSightHelper.PostValueFloat3("PositionAnalysis", "position", (float)val.X, (float)val.Y, (float)val.Z);
		}
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroAdd, OnAggroAdd);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroRemoved, OnAggroRemoved);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnBattleViewActive);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnBattleViewDisActive);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.OnAggroAdd, (Delegate)new Action<IReadOnlyList<int>>(OnAggroAdd));
		EventSystem.Instance.Remove(EEventName.OnAggroRemoved, (Delegate)new Action<IReadOnlyList<int>>(OnAggroRemoved));
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnBattleViewActive);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnBattleViewDisActive);
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	private void OnBattleViewActive()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IsBattleViewActive = true;
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int? areaId;
		if (!areaInfo.HasValue)
		{
			areaId = null;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			areaId = valueOrDefault.AreaId;
		}
		RefreshLevelTag(areaId);
	}

	private void OnBattleViewDisActive()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IsBattleViewActive = false;
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int? areaId;
		if (!areaInfo.HasValue)
		{
			areaId = null;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			areaId = valueOrDefault.AreaId;
		}
		RefreshLevelTag(areaId);
	}

	private void OnChangeArea(int? leaveAreaId, int enterAreaId)
	{
		RefreshLevelTag(enterAreaId);
	}

	private void OnClearWorld()
	{
		if (PerfSight.Instance.IsEnable && ActiveLevelName != null)
		{
			PerfSight.Instance.MarkLevelFin();
		}
		SceneLevelName = null;
		ActiveLevelName = null;
		IsBattleViewActive = false;
		IsLevelLoadCompleted = false;
	}

	private void OnBeforeLoadMap()
	{
		if (SceneLevelName == null || IsLevelLoadCompleted)
		{
			StartPersistentOrDungeon();
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		MarkLevelLoadCompleted();
	}

	private void RefreshLevelTag(int? areaId)
	{
		if (!PerfSight.Instance.IsEnable || SceneLevelName == null || !IsLevelLoadCompleted)
		{
			return;
		}
		string text = SceneLevelName;
		if (IsBattleViewActive && SceneLevelName == "Persistent")
		{
			text += "_ExploreWorld";
			if (areaId.HasValue && areaId.GetValueOrDefault() > 0)
			{
				text += $"_{"Area"}_{areaId.Value}";
			}
		}
		SetLevelTag(text);
	}

	private void SetLevelTag(string levelName, bool force = false)
	{
		if (force || !(ActiveLevelName == levelName))
		{
			PerfSight.Instance.MarkLevelFin();
			Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "MarkLevelFin", default(ReadOnlySpan<(string, object)>));
			PerfSight.Instance.MarkLevelLoad(levelName, (int?)null);
			ActiveLevelName = levelName;
			Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "开始录制MarkLevelLoad", new ReadOnlySpan<(string, object)>(("tagName", (object)levelName)));
			if (IsLevelLoadCompleted)
			{
				PerfSight.Instance.MarkLevelLoadCompleted();
			}
		}
	}

	private void OnGetPlayerBasicInfo()
	{
		string text = FunctionModel.Instance.PlayerId.ToString();
		PerfSight.Instance.SetUserId(text);
		Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "SetUserId", new ReadOnlySpan<(string, object)>(("playerId", (object)text)));
		AddPositionTimer();
	}

	public void StartPersistentOrDungeon()
	{
		if (PerfSight.Instance.IsEnable)
		{
			IsLevelLoadCompleted = false;
			IsBattleViewActive = false;
			SceneLevelName = (GameModeController.Instance.IsInInstance() ? $"Dungeon_{CreatureModel.Instance.GetInstanceId()}" : "Persistent");
			SetLevelTag(SceneLevelName, force: true);
		}
	}

	public void MarkLevelLoadCompleted()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (PerfSight.Instance.IsEnable && SceneLevelName != null)
		{
			if (!IsLevelLoadCompleted)
			{
				Log.Instance.Info((ELogModule)153, (ELogAuthor)55, "MarkLevelLoadCompleted", default(ReadOnlySpan<(string, object)>));
				PerfSight.Instance.MarkLevelLoadCompleted();
				IsLevelLoadCompleted = true;
			}
			IsBattleViewActive = UiManager.Instance.IsViewShow(EUiViewName.BattleView);
			Nullable areaInfo = AreaModel.Instance.AreaInfo;
			int? areaId;
			if (!areaInfo.HasValue)
			{
				areaId = null;
			}
			else
			{
				Area valueOrDefault = areaInfo.GetValueOrDefault();
				areaId = valueOrDefault.AreaId;
			}
			RefreshLevelTag(areaId);
		}
	}

	private void OnBattleStateChanged(bool isInFight)
	{
		if (isInFight)
		{
			FKuroPerfSightHelper.BeginExtTag("Battle");
			return;
		}
		FKuroPerfSightHelper.EndExtTag("Battle");
		ClearAggroSet();
	}

	private void OnAggroAdd(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			AggroChange(entityId, isStartFight: true);
		}
	}

	private void OnAggroRemoved(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			AggroChange(entityId, isStartFight: false);
		}
	}

	private void AggroChange(int entityId, bool isStartFight)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return;
		}
		CreatureDataComponent creatureDataComponent = val.GetComponent<CharacterActorComponent>()?.CreatureData;
		if (creatureDataComponent == null)
		{
			return;
		}
		BaseInfoComponent baseInfo = creatureDataComponent.GetBaseInfo();
		if (baseInfo != null && baseInfo.Category.MonsterMatchType.HasValue && (int)baseInfo.Category.MonsterMatchType.Value >= 2)
		{
			if (isStartFight)
			{
				FKuroPerfSightHelper.BeginExtTag($"Battle_{creatureDataComponent.GetModelConfig().描述}_{creatureDataComponent.GetPbDataId()}");
				AggroSet.Add(entityId);
			}
			else
			{
				FKuroPerfSightHelper.EndExtTag($"Battle_{creatureDataComponent.GetModelConfig().描述}_{creatureDataComponent.GetPbDataId()}");
				AggroSet.Remove(entityId);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (PerfSight.Instance.IsEnable)
		{
			FKuroPerfSightHelper.PostFrame(delta);
		}
	}

	public static PerfSightController GetOrCreateInstance()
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
		_Instance = new PerfSightController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PerfSightController()
	{
		IsEnable = true;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
