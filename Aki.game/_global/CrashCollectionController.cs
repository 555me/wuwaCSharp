using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Typing;
using UnrealEngine;

[StaticVariableRuleIgnore]
public class CrashCollectionController : ControllerBase
{
	private static readonly Stat Stat;

	private static readonly Stat QualityStat;

	private static readonly Stat QuestStat;

	private static readonly Stat TodStat;

	private static readonly Stat GateWayStat;

	private static readonly Stat HttpInfoStat;

	private static readonly FName TODTimeName;

	private static readonly FName QualityLevelName;

	private static readonly string RayTracingName;

	private static readonly string DlssFgName;

	private static readonly FName QuestIdsName;

	private static readonly FName GateWayName;

	private static readonly FName HttpInfoName;

	private static readonly Stat IsOriginFightTrueDebugStat;

	private static readonly Stat IsOriginFightFalseDebugStat;

	private static readonly Stat IsOriginCutsceneTrueDebugStat;

	private static readonly Stat IsOriginCutsceneFalseDebugStat;

	private static readonly Stat IsGameBudgetFightTrueDebugStat;

	private static readonly Stat IsGameBudgetFightFalseDebugStat;

	private static readonly Stat IsGameBudgetCutsceneTrueDebugStat;

	private static readonly Stat IsGameBudgetCutsceneFalseDebugStat;

	private static readonly Stat LoadModeInGameDebugStat;

	private static readonly Stat LoadModeInLoadingDebugStat;

	private static readonly List<int> ProcessingQuestIds;

	private static CrashCollectionController? _Instance;

	public static CrashCollectionController Instance => _Instance;

	private static Stat? CreateOriginIsFightDebugStat()
	{
		return null;
	}

	private static Stat? CreateGameBudgetIsFightDebugStat()
	{
		return null;
	}

	private static Stat? CreateOriginIsCutsceneDebugStat()
	{
		return null;
	}

	private static Stat? CreateGameBudgetIsCutsceneDebugStat()
	{
		return null;
	}

	private static Stat? CreateQualityLevelDebugStat(EGameQualitySettingLevel level)
	{
		return null;
	}

	private static Stat? CreateLoadModeDebugStat()
	{
		return null;
	}

	protected override bool OnInit()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		OnAddEvents();
		FKuroCrashCollectionController.Initialize(GlobalData.World, new FName("ActorLocation"), new FName("ActorRotation"), new FName("CameraLocation"), new FName("CameraRotation"), new FName("World"));
		return ((ControllerBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return ((ControllerBase)this).OnClear();
	}

	private static void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.TodTimeChange, (Action)OnTodTimeChange);
		EventSystem.Instance.Add(EEventName.LoginSuccess, (Delegate)new Action<string>(OnLoginSuccess));
		EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)ReConnectSuccess);
		EventSystem.Instance.Add(EEventName.OnAddNewQuest, (Delegate)new Action<TQuest>(OnAddNewQuest));
		EventSystem.Instance.Add(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Add(EEventName.SetImageQualityWithValue, (Delegate)new Action<int>(GatherQualityLevel));
		EventSystem.Instance.Add(EEventName.SetRayTracingWithValue, (Delegate)new Action<int>(GatherRayTracing));
		EventSystem.Instance.Add(EEventName.SetDLSSFGWithValue, (Delegate)new Action<int>(GatherDlssFg));
	}

	private static void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TodTimeChange, (Action)OnTodTimeChange);
		EventSystem.Instance.Remove(EEventName.LoginSuccess, (Delegate)new Action<string>(OnLoginSuccess));
		EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)ReConnectSuccess);
		EventSystem.Instance.Remove(EEventName.OnAddNewQuest, (Delegate)new Action<TQuest>(OnAddNewQuest));
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.SetImageQualityWithValue, (Delegate)new Action<int>(GatherQualityLevel));
		EventSystem.Instance.Remove(EEventName.SetRayTracingWithValue, (Delegate)new Action<int>(GatherRayTracing));
		EventSystem.Instance.Remove(EEventName.SetDLSSFGWithValue, (Delegate)new Action<int>(GatherDlssFg));
	}

	protected override void OnTick(float delta)
	{
		GatherCrashInfo();
	}

	private static void OnTodTimeChange()
	{
		GatherTODInfo();
	}

	private static void GatherCrashInfo()
	{
		CreateOriginIsFightDebugStat();
		CreateGameBudgetIsFightDebugStat();
		CreateOriginIsCutsceneDebugStat();
		CreateGameBudgetIsCutsceneDebugStat();
		CreateLoadModeDebugStat();
	}

	private static void GatherTODInfo()
	{
		TimeOfDayModel instance = TimeOfDayModel.Instance;
		if (instance != null)
		{
			string hourMinuteString = instance.GameTime.HourMinuteString;
			FCrashSightProxy.SetCustomDataByFName(ref TODTimeName, hourMinuteString);
		}
	}

	private static void GatherQualityLevel(int settingLevel)
	{
		EGameQualitySettingLevel gameQualitySettingLevel = GameSettingsDeviceRender.Instance.GameQualitySettingLevel;
		if (settingLevel != (int)gameQualitySettingLevel)
		{
			Log.Instance.Info((ELogModule)23, (ELogAuthor)37, "CrashSight GatherQualityLevel", default(ReadOnlySpan<(string, object)>));
		}
		CreateQualityLevelDebugStat(gameQualitySettingLevel);
		FCrashSightProxy.SetCustomDataByFName(ref QualityLevelName, settingLevel.ToString());
	}

	private static void GatherRayTracing(int rayTracing)
	{
		Log.Instance.Info((ELogModule)23, (ELogAuthor)37, "CrashSight GatherRayTracing", default(ReadOnlySpan<(string, object)>));
		FCrashSightProxy.SetCustomData(RayTracingName, rayTracing.ToString());
	}

	private static void GatherDlssFg(int dlssFg)
	{
		Log.Instance.Info((ELogModule)23, (ELogAuthor)37, "CrashSight GatherDlssFg", default(ReadOnlySpan<(string, object)>));
		FCrashSightProxy.SetCustomData(DlssFgName, dlssFg.ToString());
	}

	private static void OnAddNewQuest(TQuest tQuest)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		Quest quest = (Quest)tQuest;
		if ((int)quest.Type == 1 && quest.IsProgressing && !ProcessingQuestIds.Contains(quest.Id))
		{
			ProcessingQuestIds.Add(quest.Id);
			CollectionQuest();
		}
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle oldEntity)
	{
		((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
	}

	private static void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null || (int)quest.Type != 1)
		{
			return;
		}
		if ((int)state == 2)
		{
			if (!ProcessingQuestIds.Contains(questId))
			{
				ProcessingQuestIds.Add(questId);
				CollectionQuest();
			}
			return;
		}
		int num = ProcessingQuestIds.IndexOf(questId);
		if (num > -1)
		{
			ProcessingQuestIds.RemoveAt(num);
			CollectionQuest();
		}
	}

	private static void CollectionQuest()
	{
		FCrashSightProxy.SetCustomDataByFName(ref QuestIdsName, string.Join(", ", ProcessingQuestIds));
	}

	private static void OnLoginSuccess(string account)
	{
		GatherGateWayInfo();
	}

	private static void ReConnectSuccess()
	{
		GatherGateWayInfo();
	}

	private static void GatherGateWayInfo()
	{
		string reconnectHost = LoginModel.Instance.GetReconnectHost();
		int? reconnectPort = LoginModel.Instance.GetReconnectPort();
		int? num = reconnectPort;
		FCrashSightProxy.SetCustomDataByFName(ref GateWayName, reconnectHost + ":" + num);
	}

	public static void RecordHttpInfo(string info)
	{
		FCrashSightProxy.SetCustomDataByFName(ref HttpInfoName, info);
	}

	public static CrashCollectionController GetOrCreateInstance()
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
		_Instance = new CrashCollectionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CrashCollectionController()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Stat = Stat.Create("CrashCollectionController.GatherCrashInfo", "", "");
		QualityStat = Stat.Create("CrashCollectionController.GatherQualityLevel", "", "");
		QuestStat = Stat.Create("CrashCollectionController.GatherQuestInfo", "", "");
		TodStat = Stat.Create("CrashCollectionController.GatherTODInfo", "", "");
		GateWayStat = Stat.Create("CrashCollectionController.GatherGateWayInfo", "", "");
		HttpInfoStat = Stat.Create("CrashCollectionController.RecordHttpInfo", "", "");
		TODTimeName = FNameUtil.GetCheckDynamicFName("TODTime");
		QualityLevelName = FNameUtil.GetCheckDynamicFName("QualityLevel");
		RayTracingName = "RayTracing";
		DlssFgName = "DlssFG";
		QuestIdsName = FNameUtil.GetCheckDynamicFName("QuestIds");
		GateWayName = FNameUtil.GetCheckDynamicFName("GateWay");
		HttpInfoName = FNameUtil.GetCheckDynamicFName("HttpInfo");
		IsOriginFightTrueDebugStat = Stat.Create("Origin IsFight: True", "", "");
		IsOriginFightFalseDebugStat = Stat.Create("Origin IsFight: False", "", "");
		IsOriginCutsceneTrueDebugStat = Stat.Create("Origin IsCutscene: True", "", "");
		IsOriginCutsceneFalseDebugStat = Stat.Create("Origin IsCutscene: False", "", "");
		IsGameBudgetFightTrueDebugStat = Stat.Create("GameBudget IsFight: True", "", "");
		IsGameBudgetFightFalseDebugStat = Stat.Create("GameBudget IsFight: False", "", "");
		IsGameBudgetCutsceneTrueDebugStat = Stat.Create("GameBudget IsCutscene: True", "", "");
		IsGameBudgetCutsceneFalseDebugStat = Stat.Create("GameBudget IsCutscene: False", "", "");
		LoadModeInGameDebugStat = Stat.Create("LoadModel: InGame", "", "");
		LoadModeInLoadingDebugStat = Stat.Create("LoadModel: InLoading", "", "");
		ProcessingQuestIds = new List<int>();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
