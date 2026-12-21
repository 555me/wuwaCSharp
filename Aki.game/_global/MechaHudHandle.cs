using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MechaHudHandle : HudUnitHandleBase
{
	private const string HideSprintBarTagsConfigKey = "MechaHudHideSprintBarTags";

	private readonly Dictionary<int, MechaHudLongPressBar> MainHudLongPressConfigMap = new Dictionary<int, MechaHudLongPressBar>();

	private readonly Dictionary<int, int> MainHudLongPressFinishTagMap = new Dictionary<int, int>();

	private int CurLongPressBarTagId;

	private Nullable CurLongPressBarConfig;

	private IActiveBuff? CurLongPressBarBuff;

	private int CurLongPressBarBuffHandle;

	private bool LongPressBarEndPending;

	private ITagTask? CurLongPressBarFinishTagTask;

	private bool CurLongPressBarFinished;

	[StaticVariableRuleIgnore]
	private static readonly long LongPressLockOnBuffId = 7101000011L;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private BattleUiRoleData? RoleData;

	private BaseTagComponent? FrontTagComp;

	private BaseTagComponent? TagComp;

	private CharacterBuffComponent? BuffComp;

	private CreatureDataComponent? CreatureComp;

	private MechaPerformComponent? MechaPerformComp;

	private CharacterLockOnComponent? LockOnComp;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly List<ITagTask> FrontSprintBarTagTaskList = new List<ITagTask>();

	private readonly List<int> FrontSprintBarTagIds = new List<int>();

	private bool IsPlotSubtitleShowing;

	private NormalMechaHudUnitData NormalData = new NormalMechaHudUnitData();

	private MechaMainHudData MainData = new MechaMainHudData();

	private MechaLockHudData LockData = new MechaLockHudData();

	private Dictionary<EMechaHudType, (MechaHudUnitDataBase, MechaHudUnitBase)> HudUnitMap = new Dictionary<EMechaHudType, (MechaHudUnitDataBase, MechaHudUnitBase)>();

	[StaticVariableRuleIgnore]
	protected static string TargetCountKey = "MechaSkillTargetCountKey";

	[StaticVariableRuleIgnore]
	protected static string TargetEntitiesKey = "MechaSkillTargetEntitiesKey";

	[StaticVariableRuleIgnore]
	protected static string TargetSocketsKey = "MechaSkillTargetSocketsKey";

	private Dictionary<(int EntityId, string? Socket), bool> CurrentLongPressTargets = new Dictionary<(int, string), bool>();

	protected override void OnInitialize()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		RefreshFormationMechaHudConfig();
		InitFrontTags();
		InitLongPressBarConfig();
		RefreshCurRole();
		RefreshFrontSprintBarTags();
		RefreshLevelDSubtitleShowingFromPlotModel();
		UniTaskExtensions.ContinueWith<MechaMainHudUnit>(NewHudUnit<MechaMainHudUnit>(typeof(MechaMainHudUnit), "UiItem_MechHUDMain", showAfterCreate: false), (Action<MechaMainHudUnit>)((MechaMainHudUnit hudUnit) =>
		{
			if (hudUnit != null)
			{
				HudUnitMap.Add(EMechaHudType.Main, (MainData, hudUnit));
				hudUnit.InitData(NormalData, MainData);
				RefreshHp();
				RefreshSprintAttribute(force: true);
			}
		}));
		UniTaskExtensions.ContinueWith<MechaLockHudUnit>(NewHudUnit<MechaLockHudUnit>(typeof(MechaLockHudUnit), "UiItem_MechLock", showAfterCreate: false), (Action<MechaLockHudUnit>)((MechaLockHudUnit hudUnit) =>
		{
			if (hudUnit != null)
			{
				HudUnitMap.Add(EMechaHudType.Lock, (LockData, hudUnit));
				RefreshTpsLockInfo();
				RefreshLongPressLockInfo();
				RefreshLockLevel();
				hudUnit.InitData(NormalData, LockData);
			}
		}));
		EventSystem.Instance.Emit(EEventName.MechaHudHandleCreated);
	}

	protected void InitFrontTags()
	{
		foreach (string item in ConfigCommonParamById.GetStringArrayConfig("MechaHudHideSprintBarTags") ?? Array.Empty<string>())
		{
			if (!string.IsNullOrEmpty(item) && GameplayTagDefine.EGameplayTagId.TryGetValue(item, out var value))
			{
				FrontSprintBarTagIds.Add(value);
			}
		}
	}

	protected override void OnDestroyed()
	{
		foreach (KeyValuePair<EMechaHudType, (MechaHudUnitDataBase, MechaHudUnitBase)> item2 in HudUnitMap)
		{
			MechaHudUnitBase item = item2.Value.Item2;
			DestroyHudUnit(item);
		}
		HudUnitMap.Clear();
		ClearCurRoleData();
		ClearFrontSprintBarTagListeners();
		EventSystem.Instance.Emit(EEventName.MechaHudHandleDestroyed);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnAllRoleDataChanged);
		EventSystem.Instance.Add<Entity>(EEventName.BattleUiRemoveRoleData, OnRemoveRoleData);
		EventSystem.Instance.Add<long, long?, long?>(EEventName.OnMechaChangeDriver, OnMechaChangeDriver);
		EventSystem.Instance.Add<ITalkItem>(EEventName.UpdatePlotSubtitle, OnUpdatePlotSubtitle);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)OnClearPlotSubtitle);
		EventSystem.Instance.Add(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MechaFlyStrength, OnSprintAttributeChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.MechaFlyStrength, OnSprintAttributeChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnAllRoleDataChanged);
		EventSystem.Instance.Remove<Entity>(EEventName.BattleUiRemoveRoleData, OnRemoveRoleData);
		EventSystem.Instance.Remove<long, long?, long?>(EEventName.OnMechaChangeDriver, OnMechaChangeDriver);
		EventSystem.Instance.Remove<ITalkItem>(EEventName.UpdatePlotSubtitle, OnUpdatePlotSubtitle);
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)OnClearPlotSubtitle);
		EventSystem.Instance.Remove(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MechaFlyStrength, OnSprintAttributeChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.MechaFlyStrength, OnSprintAttributeChanged);
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		RefreshCurRole();
		RefreshFrontSprintBarTags();
		RefreshSprintAttribute();
		RefreshHp();
	}

	private void OnAllRoleDataChanged()
	{
		RefreshFormationMechaHudConfig();
		RefreshFrontSprintBarTags();
	}

	private void OnRemoveRoleData(Entity _)
	{
		RefreshFrontSprintBarTags();
	}

	private void OnMechaChangeDriver(long mechaId, long? newDriver, long? oldDriver)
	{
		if (mechaId == RoleData?.CreatureDataId)
		{
			NormalData.DriverRoleId = (MechaPerformComp?.GetDriverRoleId()).GetValueOrDefault();
			MarkAllUnitDirty();
		}
	}

	private void RefreshFormationMechaHudConfig()
	{
		EntityHandle? playerMecha = CharacterUtils.GetPlayerMecha();
		object obj;
		if (playerMecha == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = playerMecha.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		UpdateMechaHudConfig(((CreatureDataComponent)obj)?.GetRoleId() ?? 0);
	}

	private void UpdateMechaHudConfig(int roleId)
	{
		if (roleId != 0 && NormalData.HudConfigRoleId != roleId)
		{
			NormalData.HudConfigRoleId = roleId;
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
			NormalData.HudConfig = ConfigMechaHudConfigById.GetConfig(baseRoleId, true);
			MarkAllUnitDirty();
		}
	}

	private void RefreshCurRole()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			CreatureDataComponent? creatureDataComponent = curRoleData.CreatureDataComponent;
			if (creatureDataComponent != null && creatureDataComponent.IsMecha())
			{
				ClearCurRoleData();
				RoleData = curRoleData;
				TagComp = curRoleData.GameplayTagComponent;
				BuffComp = curRoleData.BuffComponent;
				CreatureComp = curRoleData.CreatureDataComponent;
				EntityHandle? entityHandle = curRoleData.EntityHandle;
				object mechaPerformComp;
				if (entityHandle == null)
				{
					mechaPerformComp = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					mechaPerformComp = ((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null);
				}
				MechaPerformComp = (MechaPerformComponent?)mechaPerformComp;
				EntityHandle? entityHandle2 = curRoleData.EntityHandle;
				object lockOnComp;
				if (entityHandle2 == null)
				{
					lockOnComp = null;
				}
				else
				{
					WorldEntity? entity2 = entityHandle2.Entity;
					lockOnComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterLockOnComponent>() : null);
				}
				LockOnComp = (CharacterLockOnComponent?)lockOnComp;
				NormalData.IsForeground = true;
				NormalData.DriverRoleId = (MechaPerformComp?.GetDriverRoleId()).GetValueOrDefault();
				NormalData.RoleId = CreatureComp?.GetRoleId() ?? 0;
				NormalData.EntityHandle = curRoleData.EntityHandle;
				UpdateMechaHudConfig(CreatureComp?.GetRoleId() ?? 0);
				MainData.ActorComponent = curRoleData.ActorComp;
				if (TagComp != null)
				{
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"], OnSprintTagChanged);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.运动模式.悬浮模式.低空"], OnAirTagChanged);
					NormalData.IsSprint = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"]);
					NormalData.InFight = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
					NormalData.InAir = !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.运动模式.悬浮模式.低空"]);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"], OnModeTagChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"], OnModeTagChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.探索模式"], OnModeTagChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.歼灭模式"], OnModeTagChange);
					RefreshCurMode();
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.专注模式"], OnMoveModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"], OnMoveModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"], OnMoveModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.特技"], OnMoveModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"], OnMoveModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.失能下落"], OnMoveModeChange);
					RefreshCurMoveMode();
					ListenLongPressBarTags();
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"], OnHudVisibleChange);
					RefreshHudVisible();
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.1级"], OnLockLevelChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.2级"], OnLockLevelChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.3级"], OnLockLevelChange);
					RefreshLockLevel();
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.简洁模式"], OnSimpleModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用体力条"], OnHideSprintBarChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用高度计"], OnHideAirModeChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用驾驶员信息"], OnHideDriverTagChange);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用移动模式信息"], OnHideMoveStateTagChange);
					MainData.IsSimpleMode = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.简洁模式"]);
					MainData.HideAirNode = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用高度计"]);
					MainData.HideSprintBar = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用体力条"]);
					MainData.HideDriverInfo = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用驾驶员信息"]);
					MainData.HideState = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.HUD.禁用移动模式信息"]);
					ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.能量管理.无限能量"], OnInfiniteEnduranceTagChange);
					MainData.IsUnlimitedEndurance = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.能量管理.无限能量"]);
				}
				else
				{
					NormalData.IsSprint = false;
					NormalData.InFight = false;
					NormalData.InAir = false;
				}
				BaseAttributeComponent? baseAttributeComponent = RoleData?.AttributeComponent;
				baseAttributeComponent?.AddListener((EAttributeType)3, OnHpChanged);
				baseAttributeComponent?.AddListener((EAttributeType)2, OnHpChanged);
				MarkAllUnitDirty();
				return;
			}
		}
		ClearCurRoleData();
		NormalData.IsForeground = false;
		NormalData.DriverRoleId = 0;
		NormalData.RoleId = 0;
		NormalData.EntityHandle = null;
		MainData.ActorComponent = null;
		MarkAllUnitDirty();
	}

	private T? GetUnit<T>(EMechaHudType unitType) where T : MechaHudUnitBase
	{
		if (HudUnitMap.ContainsKey(unitType))
		{
			return HudUnitMap[unitType].Item2 as T;
		}
		return null;
	}

	private MechaHudUnitBase? GetUnit(EMechaHudType unitType)
	{
		if (HudUnitMap.ContainsKey(unitType))
		{
			return HudUnitMap[unitType].Item2;
		}
		return null;
	}

	private void RefreshCurMode()
	{
		bool isExplore = RoleData != null && (TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.探索模式"]) ?? false);
		bool isAnnihilate = RoleData != null && (TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.歼灭模式"]) ?? false);
		bool isTPSLock = RoleData != null && (TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.标记.开启瞄准"]) ?? false);
		bool isLongPressLock = RoleData != null && (TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"]) ?? false);
		NormalData.IsExplore = isExplore;
		NormalData.IsAnnihilate = isAnnihilate;
		NormalData.IsTPSLock = isTPSLock;
		NormalData.IsLongPressLock = isLongPressLock;
		MarkAllUnitDirty();
	}

	private void OnLockLevelChange(int tagId, bool tagExist)
	{
		RefreshLockLevel();
	}

	private void OnSimpleModeChange(int tagId, bool tagExist)
	{
		if (MainData.IsSimpleMode != tagExist)
		{
			MainData.IsSimpleMode = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void OnHideAirModeChange(int tagId, bool tagExist)
	{
		if (MainData.HideAirNode != tagExist)
		{
			MainData.HideAirNode = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void OnHideDriverTagChange(int tagId, bool tagExist)
	{
		if (MainData.HideDriverInfo != tagExist)
		{
			MainData.HideDriverInfo = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void OnHideMoveStateTagChange(int tagId, bool tagExist)
	{
		if (MainData.HideState != tagExist)
		{
			MainData.HideState = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void OnInfiniteEnduranceTagChange(int tagId, bool tagExist)
	{
		if (MainData.IsUnlimitedEndurance != tagExist)
		{
			MainData.IsUnlimitedEndurance = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void OnHideSprintBarChange(int tagId, bool tagExist)
	{
		if (MainData.HideSprintBar != tagExist)
		{
			MainData.HideSprintBar = tagExist;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void RefreshFrontSprintBarTags()
	{
		BaseTagComponent baseTagComponent = BattleUiModel.Instance.GetCurRoleData()?.GameplayTagComponent;
		if (FrontTagComp == baseTagComponent)
		{
			return;
		}
		ClearFrontSprintBarTagListeners();
		if (baseTagComponent != null)
		{
			FrontTagComp = baseTagComponent;
			foreach (int frontSprintBarTagId in FrontSprintBarTagIds)
			{
				ITagTask tagTask = baseTagComponent.ListenForTagAddOrRemove(frontSprintBarTagId, OnFrontSprintBarTagChanged);
				if (tagTask != null)
				{
					FrontSprintBarTagTaskList.Add(tagTask);
				}
			}
		}
		RefreshFrontSprintBarVisibility();
	}

	private void OnFrontSprintBarTagChanged(int tagId, bool tagExist)
	{
		RefreshFrontSprintBarVisibility();
	}

	private void RefreshFrontSprintBarVisibility()
	{
		bool flag = FrontTagComp?.HasAnyTag(FrontSprintBarTagIds) ?? false;
		if (MainData.HideSprintBarByFrontTag != flag)
		{
			MainData.HideSprintBarByFrontTag = flag;
			GetUnit(EMechaHudType.Main)?.MarkDataDirty();
		}
	}

	private void ClearFrontSprintBarTagListeners()
	{
		foreach (ITagTask frontSprintBarTagTask in FrontSprintBarTagTaskList)
		{
			frontSprintBarTagTask.EndTask();
		}
		FrontSprintBarTagTaskList.Clear();
		FrontTagComp = null;
	}

	private void RefreshLockLevel()
	{
		int lockLevel = 0;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.1级"]))
		{
			lockLevel = 1;
		}
		BaseTagComponent? tagComp2 = TagComp;
		if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.2级"]))
		{
			lockLevel = 2;
		}
		BaseTagComponent? tagComp3 = TagComp;
		if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定等级.3级"]))
		{
			lockLevel = 3;
		}
		LockData.LockLevel = lockLevel;
		GetUnit(EMechaHudType.Lock)?.MarkDataDirty();
	}

	private void RefreshCurMoveMode()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.特技"]))
		{
			NormalData.MoveState = EMechaMoveState.Trick;
		}
		else
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.失能下落"]))
			{
				NormalData.MoveState = EMechaMoveState.EngineOff;
			}
			else
			{
				BaseTagComponent? tagComp3 = TagComp;
				if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.专注模式"]))
				{
					NormalData.MoveState = EMechaMoveState.FocusFly;
				}
				else
				{
					BaseTagComponent? tagComp4 = TagComp;
					if (tagComp4 != null && tagComp4.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"]))
					{
						NormalData.MoveState = EMechaMoveState.JetFly;
					}
					else
					{
						BaseTagComponent? tagComp5 = TagComp;
						if (tagComp5 != null && tagComp5.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]))
						{
							NormalData.MoveState = EMechaMoveState.Diving;
						}
						else
						{
							BaseTagComponent? tagComp6 = TagComp;
							if (tagComp6 != null && tagComp6.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"]))
							{
								NormalData.MoveState = EMechaMoveState.Moving;
							}
						}
					}
				}
			}
		}
		MarkAllUnitDirty();
	}

	private void ClearCurRoleData()
	{
		if (RoleData != null)
		{
			BaseAttributeComponent? attributeComponent = RoleData.AttributeComponent;
			attributeComponent?.RemoveListener((EAttributeType)3, OnHpChanged);
			attributeComponent?.RemoveListener((EAttributeType)2, OnHpChanged);
			RoleData = null;
		}
		TagComp = null;
		BuffComp = null;
		LockOnComp = null;
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		CurrentLongPressTargets.Clear();
		StopLongPressBar();
		LockData.ClearAllFlag = true;
	}

	private void OnSprintTagChanged(int tagId, bool tagExist)
	{
		NormalData.IsSprint = tagExist;
		MarkAllUnitDirty();
	}

	private void OnFightTagChanged(int tagId, bool tagExist)
	{
		NormalData.InFight = tagExist;
		MarkAllUnitDirty();
	}

	private void OnAirTagChanged(int tagId, bool tagExist)
	{
		NormalData.InAir = !tagExist;
		MarkAllUnitDirty();
	}

	private void OnMoveModeChange(int tagId, bool tagExist)
	{
		RefreshCurMoveMode();
	}

	private void OnModeTagChange(int tagId, bool tagExist)
	{
		RefreshCurMode();
	}

	private void OnSprintAttributeChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshSprintAttribute();
	}

	private void OnHpChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshHp();
	}

	private void RefreshSprintAttribute(bool force = false)
	{
		MechaMainHudUnit unit = GetUnit<MechaMainHudUnit>(EMechaHudType.Main);
		if (unit != null)
		{
			float progress = 0f;
			float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MechaFlyStrength);
			float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.MechaFlyStrength);
			if (max > 0f)
			{
				progress = value / max;
			}
			unit.SetEnduranceProgress(progress, force);
		}
	}

	private void RefreshHp()
	{
		MechaMainHudUnit unit = GetUnit<MechaMainHudUnit>(EMechaHudType.Main);
		if (unit == null)
		{
			return;
		}
		float hpPercent = 0f;
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		if (baseAttributeComponent != null)
		{
			float currentValue = baseAttributeComponent.GetCurrentValue((EAttributeType)3);
			float currentValue2 = baseAttributeComponent.GetCurrentValue((EAttributeType)2);
			if (currentValue2 > 0f)
			{
				hpPercent = currentValue / currentValue2;
			}
		}
		unit?.SetHpPercent(hpPercent);
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		if (TagComp != null)
		{
			ITagTask tagTask = TagComp.ListenForTagAddOrRemove(tagId, callback.Invoke);
			if (tagTask != null)
			{
				TagTaskList.Add(tagTask);
			}
		}
	}

	public override void OnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		MechaMainHudUnit unit = GetUnit<MechaMainHudUnit>(EMechaHudType.Main);
		if (unit != null && last != now && ((int)last == 5 || (int)now == 5))
		{
			unit?.RefreshKeyNode();
			unit?.RefreshRotateMachineSpeed();
		}
	}

	public void MarkAllUnitDirty()
	{
		foreach (KeyValuePair<EMechaHudType, (MechaHudUnitDataBase, MechaHudUnitBase)> item in HudUnitMap)
		{
			item.Value.Item2.MarkDataDirty();
		}
	}

	public void ClearTpsLockInfo()
	{
		SetTpsLockInfo(null, null);
	}

	public void RefreshTpsLockInfo()
	{
		if (LockOnComp == null)
		{
			ClearTpsLockInfo();
			return;
		}
		ShowTargetInfo targetInfo = LockOnComp.GetTargetInfo();
		SetTpsLockInfo(targetInfo.ShowTarget, targetInfo.SocketName);
	}

	private void SetTpsLockInfo(EntityHandle? targetEntity, string? socketName)
	{
		if (LockData.TargetEntity?.Id != targetEntity?.Id || !(LockData.TargetSocketName == socketName))
		{
			LockData.TargetEntity = targetEntity;
			LockData.TargetSocketName = socketName;
			GetUnit(EMechaHudType.Lock)?.MarkDataDirty();
		}
	}

	public void RefreshLongPressRemainingTime()
	{
		if (BuffComp == null)
		{
			LockData.LockOnRemainingPercent = 0f;
		}
		if (Buff != null && BuffComp?.GetBuffByHandle(BuffHandle) != null)
		{
			LockData.LockOnRemainingPercent = Buff.GetRemainDuration() / Buff.Duration;
			return;
		}
		if (LongPressLockOnBuffId != 0L)
		{
			Buff = BuffComp?.GetBuffById(LongPressLockOnBuffId);
			BuffHandle = Buff?.Handle ?? 0;
		}
		else
		{
			Buff = null;
			BuffHandle = 0;
		}
		if (Buff == null || Buff.Duration == 0f)
		{
			LockData.LockOnRemainingPercent = 0f;
		}
		else
		{
			LockData.LockOnRemainingPercent = Buff.GetRemainDuration() / Buff.Duration;
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		RefreshTpsLockInfo();
		RefreshLongPressLockInfo();
		RefreshLongPressRemainingTime();
		RefreshMainHudLongPressBar();
	}

	private void InitLongPressBarConfig()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		MainHudLongPressConfigMap.Clear();
		MainHudLongPressFinishTagMap.Clear();
		IReadOnlyList<MechaHudLongPressBar> configList = ConfigMechaHudLongPressBarAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (MechaHudLongPressBar item in configList)
		{
			MechaHudLongPressBar current = item;
			string startTag = current.StartTag;
			if (string.IsNullOrEmpty(startTag))
			{
				continue;
			}
			if (!GameplayTagDefine.EGameplayTagId.TryGetValue(startTag, out var value) || value == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", current.Id);
				buffer[1] = ("StartTag", startTag);
				instance.Warn((ELogModule)35, (ELogAuthor)114, "[MechaHud]长按进度条StartTag无法解析", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (!MainHudLongPressConfigMap.TryAdd(value, current))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Id", current.Id);
				buffer2[1] = ("StartTag", startTag);
				instance2.Warn((ELogModule)35, (ELogAuthor)114, "[MechaHud]长按进度条StartTag重复，已跳过后者", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			string finishTag = current.FinishTag;
			if (!string.IsNullOrEmpty(finishTag))
			{
				if (GameplayTagDefine.EGameplayTagId.TryGetValue(finishTag, out var value2) && value2 != 0)
				{
					MainHudLongPressFinishTagMap[value] = value2;
					continue;
				}
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Id", current.Id);
				buffer3[1] = ("FinishTag", finishTag);
				instance3.Warn((ELogModule)35, (ELogAuthor)114, "[MechaHud]长按进度条FinishTag无法解析", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
	}

	private void ListenLongPressBarTags()
	{
		foreach (KeyValuePair<int, MechaHudLongPressBar> item in MainHudLongPressConfigMap)
		{
			ListenForTagAddOrRemove(item.Key, OnLongPressBarTagChanged);
		}
		foreach (KeyValuePair<int, MechaHudLongPressBar> item2 in MainHudLongPressConfigMap)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(item2.Key))
			{
				TryStartLongPressBar(item2.Key);
			}
		}
	}

	private void OnLongPressBarTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			TryStartLongPressBar(tagId);
		}
		else if (tagId == CurLongPressBarTagId)
		{
			LongPressBarEndPending = true;
		}
	}

	private void TryStartLongPressBar(int tagId)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!MainHudLongPressConfigMap.TryGetValue(tagId, out var value))
		{
			return;
		}
		if (CurLongPressBarTagId != 0 && !LongPressBarEndPending)
		{
			if (tagId == CurLongPressBarTagId)
			{
				return;
			}
			ref Nullable curLongPressBarConfig = ref CurLongPressBarConfig;
			int num;
			if (!curLongPressBarConfig.HasValue)
			{
				num = int.MaxValue;
			}
			else
			{
				MechaHudLongPressBar valueOrDefault = curLongPressBarConfig.GetValueOrDefault();
				num = valueOrDefault.Priority;
			}
			int num2 = num;
			if (value.Priority > num2)
			{
				return;
			}
		}
		StopLongPressBarFinishTagListen();
		CurLongPressBarTagId = tagId;
		CurLongPressBarConfig = value;
		CurLongPressBarBuff = null;
		CurLongPressBarBuffHandle = 0;
		LongPressBarEndPending = false;
		CurLongPressBarFinished = false;
		int valueOrDefault2 = MainHudLongPressFinishTagMap.GetValueOrDefault(tagId, 0);
		if (valueOrDefault2 != 0 && TagComp != null)
		{
			CurLongPressBarFinished = TagComp.HasTag(valueOrDefault2);
			CurLongPressBarFinishTagTask = TagComp.ListenForTagAddOrRemove(valueOrDefault2, OnLongPressBarFinishTagChanged);
		}
		GetUnit<MechaMainHudUnit>(EMechaHudType.Main)?.ShowLongPressProgress(GetLongPressBarPercent(), value.BarText);
	}

	private void OnLongPressBarFinishTagChanged(int tagId, bool tagExist)
	{
		if (tagExist && CurLongPressBarTagId != 0)
		{
			ResetLongPressBarState();
			GetUnit<MechaMainHudUnit>(EMechaHudType.Main)?.FinishLongPressProgress();
		}
	}

	private void RefreshMainHudLongPressBar()
	{
		if (LongPressBarEndPending)
		{
			EndLongPressBar();
		}
		else if (CurLongPressBarTagId != 0)
		{
			if (TagComp == null)
			{
				StopLongPressBar();
			}
			else
			{
				GetUnit<MechaMainHudUnit>(EMechaHudType.Main)?.RefreshLongPressProgress(GetLongPressBarPercent());
			}
		}
	}

	private float GetLongPressBarPercent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable curLongPressBarConfig = ref CurLongPressBarConfig;
		long num;
		MechaHudLongPressBar valueOrDefault;
		if (!curLongPressBarConfig.HasValue)
		{
			num = 0L;
		}
		else
		{
			valueOrDefault = curLongPressBarConfig.GetValueOrDefault();
			num = valueOrDefault.BuffId;
		}
		long num2 = num;
		if (num2 == 0L || BuffComp == null)
		{
			return 0f;
		}
		if (CurLongPressBarBuff == null || BuffComp.GetBuffByHandle(CurLongPressBarBuffHandle) == null)
		{
			CurLongPressBarBuff = BuffComp.GetBuffById(num2);
			CurLongPressBarBuffHandle = CurLongPressBarBuff?.Handle ?? 0;
		}
		if (CurLongPressBarBuff == null || CurLongPressBarBuff.Duration <= 0f)
		{
			return 0f;
		}
		float num3 = CurLongPressBarBuff.GetRemainDuration() / CurLongPressBarBuff.Duration;
		ref Nullable curLongPressBarConfig2 = ref CurLongPressBarConfig;
		if (curLongPressBarConfig2.HasValue)
		{
			valueOrDefault = curLongPressBarConfig2.GetValueOrDefault();
			if (valueOrDefault.Direction == 0)
			{
				num3 = 1f - num3;
			}
		}
		return num3;
	}

	private void EndLongPressBar()
	{
		LongPressBarEndPending = false;
		if (CurLongPressBarTagId != 0)
		{
			int valueOrDefault = MainHudLongPressFinishTagMap.GetValueOrDefault(CurLongPressBarTagId, 0);
			bool num = valueOrDefault == 0 || CurLongPressBarFinished || (TagComp?.HasTag(valueOrDefault) ?? false);
			ResetLongPressBarState();
			MechaMainHudUnit unit = GetUnit<MechaMainHudUnit>(EMechaHudType.Main);
			if (num)
			{
				unit?.FinishLongPressProgress();
			}
			else
			{
				unit?.BreakLongPressProgress();
			}
		}
	}

	private void StopLongPressBar()
	{
		if (CurLongPressBarTagId == 0)
		{
			StopLongPressBarFinishTagListen();
			LongPressBarEndPending = false;
			CurLongPressBarFinished = false;
		}
		else
		{
			ResetLongPressBarState();
			GetUnit<MechaMainHudUnit>(EMechaHudType.Main)?.BreakLongPressProgress();
		}
	}

	private void StopLongPressBarFinishTagListen()
	{
		if (CurLongPressBarFinishTagTask != null)
		{
			CurLongPressBarFinishTagTask.EndTask();
			CurLongPressBarFinishTagTask = null;
		}
	}

	private void ResetLongPressBarState()
	{
		StopLongPressBarFinishTagListen();
		CurLongPressBarTagId = 0;
		CurLongPressBarConfig = null;
		CurLongPressBarBuff = null;
		CurLongPressBarBuffHandle = 0;
		LongPressBarEndPending = false;
		CurLongPressBarFinished = false;
	}

	protected void RefreshLongPressLockInfo()
	{
		if (RoleData == null)
		{
			ClearLongPressLockInfo();
			return;
		}
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(RoleData.EntityHandle.Id, TargetCountKey);
		if (intValueByEntity == 0)
		{
			ClearLongPressLockInfo();
			return;
		}
		IList<int> intValuesByEntity = BlackboardController.Instance.GetIntValuesByEntity(RoleData.EntityHandle.Id, TargetEntitiesKey);
		IList<string> stringValuesByEntity = BlackboardController.Instance.GetStringValuesByEntity(RoleData.EntityHandle.Id, TargetSocketsKey);
		bool flag = false;
		foreach (KeyValuePair<(int, string), bool> currentLongPressTarget in CurrentLongPressTargets)
		{
			CurrentLongPressTargets[currentLongPressTarget.Key] = false;
		}
		for (int i = 0; i < intValueByEntity; i++)
		{
			if (CurrentLongPressTargets.ContainsKey((intValuesByEntity[i], stringValuesByEntity[i])))
			{
				CurrentLongPressTargets[(intValuesByEntity[i], stringValuesByEntity[i])] = true;
				continue;
			}
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(intValuesByEntity[i]);
			if (entityById != null && entityById.Valid)
			{
				OnSkillAddCustomLockInfo(entityById, stringValuesByEntity[i]);
				CurrentLongPressTargets.Add((intValuesByEntity[i], stringValuesByEntity[i]), value: true);
				flag = true;
			}
		}
		List<(int, string)> list = new List<(int, string)>();
		foreach (KeyValuePair<(int, string), bool> currentLongPressTarget2 in CurrentLongPressTargets)
		{
			if (!currentLongPressTarget2.Value)
			{
				flag = true;
				OnSkillRemoveCustomLockInfo(currentLongPressTarget2.Key.Item1, currentLongPressTarget2.Key.Item2);
				list.Add((currentLongPressTarget2.Key.Item1, currentLongPressTarget2.Key.Item2));
			}
		}
		foreach (var item in list)
		{
			CurrentLongPressTargets.Remove(item);
		}
		if (flag)
		{
			GetUnit(EMechaHudType.Lock)?.MarkDataDirty();
		}
	}

	private void ClearLongPressLockInfo()
	{
		if (CurrentLongPressTargets.Count > 0)
		{
			LockData.ClearAllFlag = true;
			CurrentLongPressTargets.Clear();
			GetUnit(EMechaHudType.Lock)?.MarkDataDirty();
		}
	}

	private void OnSkillAddCustomLockInfo(EntityHandle targetHandle, string? socketName)
	{
		LockData.NewLockOnInfos.Add((targetHandle, socketName));
	}

	private void OnSkillRemoveCustomLockInfo(int entityId, string? socketName)
	{
		LockData.ExpiredLockOnInfos.Add((entityId, socketName));
	}

	private void OnHudVisibleChange(int tagId, bool tagExist)
	{
		RefreshHudVisible();
	}

	private void RefreshHudVisible()
	{
		NormalMechaHudUnitData normalData = NormalData;
		BaseTagComponent? tagComp = TagComp;
		normalData.ShouldHudVisible = tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.禁用HUD界面"]);
		MarkAllUnitDirty();
	}

	private void OnUpdatePlotSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		SetPlotSubtitleShowing(showing: true);
	}

	private void OnClearPlotSubtitle()
	{
		SetPlotSubtitleShowing(showing: false);
	}

	private void OnPlotConfigChanged()
	{
		RefreshLevelDSubtitleShowing();
	}

	private static bool IsInLevelDPlot()
	{
		return PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD;
	}

	private void SetPlotSubtitleShowing(bool showing)
	{
		IsPlotSubtitleShowing = showing;
		RefreshLevelDSubtitleShowing();
	}

	private void RefreshLevelDSubtitleShowing()
	{
		bool flag = IsPlotSubtitleShowing && IsInLevelDPlot();
		if (NormalData.IsLevelDSubtitleShowing != flag)
		{
			NormalData.IsLevelDSubtitleShowing = flag;
			MarkAllUnitDirty();
		}
	}

	private void RefreshLevelDSubtitleShowingFromPlotModel()
	{
		SetPlotSubtitleShowing(PlotModel.Instance.CurTalkItem != null);
	}

	public UUIItem? GetCommunicateBoxContainer()
	{
		return GetUnit<MechaMainHudUnit>(EMechaHudType.Main)?.GetCommunicateBoxContainer();
	}

	public void SetCommunicationVisible(bool visible)
	{
		MainData.IsInCommunicate = visible;
		GetUnit(EMechaHudType.Main)?.MarkDataDirty();
	}
}
