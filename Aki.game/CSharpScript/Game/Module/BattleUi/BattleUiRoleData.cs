using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.SpecialRoleData;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiRoleData
{
	[StaticVariableRuleIgnore]
	public static readonly int[] HideElementTagList = new int[6]
	{
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定冷凝能量"],
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定导电能量"],
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定气动能量"],
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定衍射能量"],
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定解离能量"],
		GameplayTagDefine.EGameplayTagId["功能.人物属性.锁定高温能量"]
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, ERoleSpecialState> SpecialStateTagMap = new Dictionary<int, ERoleSpecialState>
	{
		[GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨"]] = ERoleSpecialState.RailSlide,
		[GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.滑轨移动中"]] = ERoleSpecialState.MotorcycleRailMove,
		[GameplayTagDefine.EGameplayTagId["关卡.海底试验场.UI显示标识"]] = ERoleSpecialState.SlowTimeWorld,
		[GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.移动端浮游炮攻击按钮"]] = ERoleSpecialState.MotorcycleCannon,
		[GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.新手教程.屏蔽弱点"]] = ERoleSpecialState.ForbidWeakness,
		[GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用第一人称"]] = ERoleSpecialState.MotorcycleFirstPersonDisabled,
		[GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏状态功能.隐藏战斗UI仅允许战斗输入"]] = ERoleSpecialState.OnlyAllowFightInput,
		[GameplayTagDefine.EGameplayTagId["关卡.副本.3_8花瓣玩法"]] = ERoleSpecialState.PetalMechanic,
		[GameplayTagDefine.EGameplayTagId["行为状态.位置状态.花苞抓握"]] = ERoleSpecialState.HuntBulbs
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, Func<BattleUiSpecialRoleDataBase>> SpecialRoleDataClassMap = new Dictionary<int, Func<BattleUiSpecialRoleDataBase>>
	{
		{
			1207,
			() => new BattleUiSpecialRoleDataLuPa()
		},
		{
			1608,
			() => new BattleUiSpecialRoleDataFuLuoLuo()
		},
		{
			1210,
			() => new BattleUiSpecialRoleDataAiMiSi()
		},
		{
			1109,
			() => new BattleUiSpecialRoleDataLuoSeLa()
		},
		{
			1413,
			() => new BattleUiSpecialRoleDataQingXiao()
		},
		{
			1312,
			() => new BattleUiSpecialRoleDataSuoMing()
		},
		{
			1311,
			() => new BattleUiSpecialRoleDataXinYueHu()
		},
		{
			5051,
			() => new BattleUiSpecialRoleDataLittleFox()
		}
	};

	private static readonly int SwimTag = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"];

	private static readonly int AllowDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用潜水"];

	private static readonly int DisableDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用潜水"];

	private static readonly int EnableDivingUiTagId = GameplayTagDefine.EGameplayTagId["UI.角色.技能按钮.准用潜水"];

	public bool IsCurEntity;

	public EntityHandle? EntityHandle;

	public BaseAttributeComponent? AttributeComponent;

	public BaseTagComponent? GameplayTagComponent;

	public RoleElementComponent? RoleElementComponent;

	public CharacterBuffComponent? BuffComponent;

	public CharacterShieldComponent? ShieldComponent;

	public CombatValComponent? CombatValComponent;

	public RoleQteComponent? RoleQteComponent;

	public CreatureDataComponent? CreatureDataComponent;

	public BaseDeathComponent? BaseDeathComponent;

	public CharacterActorComponent? ActorComp;

	public EElementType? ElementType;

	public Nullable ElementConfig;

	public Nullable ElementColor;

	public Nullable ElementLinearColor;

	public Nullable UltimateSkillColor;

	public long CreatureDataId;

	public int CreatureRoleId;

	public int? CreatureSkinId;

	public Nullable RoleConfig;

	public Nullable RoleBattleViewInfo;

	public Nullable HeadIconEnergyBarConfig;

	public int QteCdTagId;

	private ITagTask? QteCdTagTask;

	public Dictionary<ERoleSpecialState, bool> SpecialStateMap = new Dictionary<ERoleSpecialState, bool>();

	public bool MorphShowSpecialEnergyBar = true;

	public bool OnlyBattleInput;

	public bool HasEnergyTag;

	public bool CheckEnergyTag;

	public string? OverrideRoleHeadIcon;

	public bool HasEnableDivingUiTag;

	public bool IsMecha;

	private readonly List<ITagTask> TagSignificantChangedTaskList = new List<ITagTask>();

	private BattleUiSpecialRoleDataBase? SpecialData;

	public void Init(EntityHandle handle, bool isCurEntity)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle = handle;
		IsCurEntity = isCurEntity;
		AttributeComponent = ((Entity)handle.Entity).GetComponent<BaseAttributeComponent>();
		GameplayTagComponent = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		RoleElementComponent = ((Entity)handle.Entity).GetComponent<RoleElementComponent>();
		BuffComponent = ((Entity)handle.Entity).GetComponent<CharacterBuffComponent>();
		ShieldComponent = ((Entity)handle.Entity).GetComponent<CharacterShieldComponent>();
		CombatValComponent = ((Entity)handle.Entity).GetComponent<CombatValComponent>();
		RoleQteComponent = ((Entity)handle.Entity).GetComponent<RoleQteComponent>();
		CreatureDataComponent = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		BaseDeathComponent = ((Entity)handle.Entity).GetComponent<BaseDeathComponent>();
		ActorComp = ((Entity)handle.Entity).GetComponent<CharacterActorComponent>();
		ElementType = ((EElementType?)AttributeComponent?.GetCurrentValue((EAttributeType)97)).GetValueOrDefault();
		ElementConfig = ElementInfoConfig.Instance.GetElementInfo((int)ElementType.Value);
		ElementInfo value = ElementConfig.Value;
		ElementColor = FColor.FromHex(value.ElementColor);
		FColor value2 = ElementColor.Value;
		ElementLinearColor = new FLinearColor(ref value2);
		value = ElementConfig.Value;
		UltimateSkillColor = FColor.FromHex(value.UltimateSkillColor);
		CreatureRoleId = CreatureDataComponent?.GetRoleId() ?? 0;
		CreatureDataId = CreatureDataComponent?.GetCreatureDataId() ?? 0;
		CreatureSkinId = CreatureDataComponent?.GetSkinId();
		RoleConfig = CreatureDataComponent?.GetRoleConfig();
		if (RoleConfig.HasValue)
		{
			RoleInfo value3 = RoleConfig.Value;
			if (value3.RoleType == 2)
			{
				value3 = RoleConfig.Value;
				RoleBattleViewInfo = ConfigRoleBattleViewInfoById.GetConfig(value3.Id, true);
			}
			BattleUiModel instance = BattleUiModel.Instance;
			value3 = RoleConfig.Value;
			HeadIconEnergyBarConfig = instance.GetHeadIconEnergyBarConfig(value3.Id);
			Dictionary<int, Func<BattleUiSpecialRoleDataBase>> specialRoleDataClassMap = SpecialRoleDataClassMap;
			value3 = RoleConfig.Value;
			if (specialRoleDataClassMap.TryGetValue(value3.Id, out Func<BattleUiSpecialRoleDataBase> value4))
			{
				SpecialData = value4();
				SpecialData.Init(this);
			}
		}
		IsMecha = CreatureDataComponent?.IsMecha() ?? false;
		if (IsMecha)
		{
			HudUnitController.Instance.TryCreateHudWithCount(EHudUnitType.MechaHud);
		}
		AddEntityEvents();
	}

	public void OnChangeRole(bool isCurEntity)
	{
		IsCurEntity = isCurEntity;
		SpecialData?.OnChangeRole(isCurEntity);
	}

	public void Clear()
	{
		RemoveEntityEvents();
		CreatureDataComponent? creatureDataComponent = CreatureDataComponent;
		if (creatureDataComponent != null && creatureDataComponent.IsMecha())
		{
			HudUnitController.Instance.TryDestroyHudWithCount(EHudUnitType.MechaHud, () => !MechaController.Instance.IsMechaCreateQueueEmpty());
		}
		if (SpecialData != null)
		{
			SpecialData.Clear();
			SpecialData = null;
		}
		if (IsCurEntity)
		{
			SpecialStateMap.Clear();
			BattleUiModel.Instance.RefreshAllRoleSpecialState();
		}
		AttributeComponent = null;
		GameplayTagComponent = null;
		RoleElementComponent = null;
		BuffComponent = null;
		ShieldComponent = null;
		CombatValComponent = null;
		RoleQteComponent = null;
		CreatureDataComponent = null;
		BaseDeathComponent = null;
		ActorComp = null;
		ElementType = null;
		ElementConfig = null;
		ElementColor = null;
		ElementLinearColor = null;
		UltimateSkillColor = null;
		CreatureDataId = 0L;
		CreatureRoleId = 0;
		RoleConfig = null;
		RoleBattleViewInfo = null;
		HeadIconEnergyBarConfig = null;
		QteCdTagId = 0;
		CheckEnergyTag = false;
		HasEnergyTag = false;
	}

	private void AddEntityEvents()
	{
		int[] hideElementTagList = HideElementTagList;
		foreach (int tagId in hideElementTagList)
		{
			ListenForTagSignificantChanged(tagId, OnElementHideTagChanged);
		}
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"], OnDeadTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE"], OnQteEnableTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"], OnQteEnableTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.QTE"], OnUseQteTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.协奏充能完成"], OnConcertoEnableTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["关卡.滑水.专用UI"], OnMigrationTagChanged, checkExistImmediately: true);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["关卡.圣火追逐.专用ui"], OnFlyRaceTagChanged, checkExistImmediately: true);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"], OnSwimTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用潜水"], OnSwimTagChanged);
		ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用潜水"], OnSwimTagChanged);
		RefreshSwimTags();
		foreach (int key in SpecialStateTagMap.Keys)
		{
			ListenForTagSignificantChanged(key, OnRoleSpecialStateTagChanged, checkExistImmediately: true);
		}
		EventSystem.Instance.AddWithTarget((object)EntityHandle.Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(CharOnDirectionStateChanged));
		EventSystem.Instance.AddWithTarget<float>(EntityHandle.Entity, EEventName.CharShieldChange, OnShieldChanged);
		CombatValComponent?.AddCombatValListener((CombatValType)1, OnVirtualHpChanged);
		UpdateQteCdTagListen();
		EventSystem.Instance.AddWithTarget(EntityHandle.Entity, EEventName.CharQteTagRowNameChanged, OnQteTagRowNameChanged);
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent != null)
		{
			attributeComponent.AddListener((EAttributeType)3, OnHealthChanged);
			attributeComponent.AddListener((EAttributeType)2, OnHealthChanged);
			attributeComponent.AddListener((EAttributeType)1, OnLevelChanged);
			attributeComponent.AddListener((EAttributeType)77, OnElementEnergyChanged);
			attributeComponent.AddListener((EAttributeType)76, OnElementEnergyChanged);
			attributeComponent.AddListener((EAttributeType)60, OnEnergyChanged);
			attributeComponent.AddListener((EAttributeType)59, OnEnergyChanged);
		}
	}

	private void RemoveEntityEvents()
	{
		foreach (ITagTask tagSignificantChangedTask in TagSignificantChangedTaskList)
		{
			tagSignificantChangedTask.EndTask();
		}
		TagSignificantChangedTaskList.Clear();
		if (QteCdTagTask != null)
		{
			QteCdTagTask.EndTask();
			QteCdTagTask = null;
		}
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle.Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(CharOnDirectionStateChanged));
			EventSystem.Instance.RemoveWithTarget<float>(EntityHandle.Entity, EEventName.CharShieldChange, OnShieldChanged);
			if (CombatValComponent != null)
			{
				CombatValComponent.RemoveCombatValListener((CombatValType)1, OnVirtualHpChanged);
			}
			EventSystem.Instance.RemoveWithTarget(EntityHandle.Entity, EEventName.CharQteTagRowNameChanged, OnQteTagRowNameChanged);
			BaseAttributeComponent attributeComponent = AttributeComponent;
			if (attributeComponent != null)
			{
				attributeComponent.RemoveListener((EAttributeType)3, OnHealthChanged);
				attributeComponent.RemoveListener((EAttributeType)2, OnHealthChanged);
				attributeComponent.RemoveListener((EAttributeType)1, OnLevelChanged);
				attributeComponent.RemoveListener((EAttributeType)77, OnElementEnergyChanged);
				attributeComponent.RemoveListener((EAttributeType)76, OnElementEnergyChanged);
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "BattelUi清理RoleData时，Entity不合法", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ListenForTagSignificantChanged(int tagId, BaseTagComponent.TTagSwitchedCallback callback, bool checkExistImmediately = false)
	{
		if (checkExistImmediately)
		{
			BaseTagComponent? gameplayTagComponent = GameplayTagComponent;
			if (gameplayTagComponent != null && gameplayTagComponent.HasTag(tagId))
			{
				callback(tagId, tagExist: true);
			}
		}
		ITagTask tagTask = GameplayTagComponent.ListenForTagAddOrRemove(tagId, callback);
		if (tagTask != null)
		{
			TagSignificantChangedTaskList.Add(tagTask);
		}
	}

	private void OnElementEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiElementEnergyChanged, EntityHandle.Id);
	}

	private void OnEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiEnergyChanged, EntityHandle.Id);
	}

	private void OnElementHideTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiElementHideTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnDeadTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiDeadTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnQteEnableTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiQteEnableTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnQteCdTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiQteCdTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnUseQteTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiUseQteTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnConcertoEnableTagChanged(int tagId, bool tagExist)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiConcertoEnableTagChanged, EntityHandle.Id, tagId, tagExist);
	}

	private void OnMigrationTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			HudUnitController.Instance.TryCreateHud(EHudUnitType.MigrationStrength);
		}
	}

	private void OnFlyRaceTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			HudUnitController.Instance.TryCreateHud(EHudUnitType.FlyRaceStrength);
		}
	}

	private void OnSwimTagChanged(int TagId, bool tagExist)
	{
		RefreshSwimTags();
	}

	private void RefreshSwimTags(bool bForce = false)
	{
		if (GameplayTagComponent == null)
		{
			return;
		}
		bool flag = GameplayTagComponent.HasTag(SwimTag) && GameplayTagComponent.HasTag(AllowDivingTagId) && !GameplayTagComponent.HasTag(DisableDivingTagId);
		if (!((flag != HasEnableDivingUiTag) | bForce))
		{
			return;
		}
		HasEnableDivingUiTag = flag;
		if (HasEnableDivingUiTag)
		{
			if (!GameplayTagComponent.HasTag(EnableDivingUiTagId))
			{
				GameplayTagComponent.AddTag(EnableDivingUiTagId);
			}
		}
		else if (GameplayTagComponent.HasTag(EnableDivingUiTagId))
		{
			GameplayTagComponent.RemoveTag(EnableDivingUiTagId);
		}
	}

	private void OnRoleSpecialStateTagChanged(int tagId, bool tagExist)
	{
		if (SpecialStateTagMap.TryGetValue(tagId, out var value))
		{
			SpecialStateMap[value] = tagExist;
			if (IsCurEntity)
			{
				BattleUiModel.Instance.RefreshRoleSpecialState(value);
			}
		}
	}

	private void CharOnDirectionStateChanged(ECharDirectionState oldDirectionState, ECharDirectionState newDirectionState)
	{
		if (IsCurEntity && oldDirectionState != newDirectionState)
		{
			EventSystem.Instance.Emit(EEventName.OnAimStateChanged);
		}
	}

	private void OnShieldChanged(float shield)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiShieldChanged, EntityHandle.Id);
	}

	private void OnVirtualHpChanged(float value, bool isDecaying)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiVirtualHpChanged, EntityHandle.Id, value, isDecaying);
	}

	private void OnQteTagRowNameChanged()
	{
		UpdateQteCdTagListen();
	}

	private void UpdateQteCdTagListen()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RoleQteComponent? roleQteComponent = RoleQteComponent;
		int? num;
		if (roleQteComponent == null)
		{
			num = null;
		}
		else
		{
			SQteTag? qteTagData = roleQteComponent.GetQteTagData();
			num = ((qteTagData != null) ? new int?(GameplayTagExtensions.TagId(qteTagData.NoTag)) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		if (valueOrDefault != QteCdTagId)
		{
			if (QteCdTagTask != null)
			{
				QteCdTagTask.EndTask();
				QteCdTagTask = null;
			}
			QteCdTagId = valueOrDefault;
			if (QteCdTagId != 0)
			{
				QteCdTagTask = GameplayTagComponent.ListenForTagAddOrRemove(valueOrDefault, OnQteCdTagChanged);
			}
		}
	}

	private void OnHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiHealthChanged, EntityHandle.Id);
	}

	private void OnLevelChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiLevelChanged, EntityHandle.Id);
	}

	public bool GetTopButtonVisible()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleBattleViewInfo.HasValue)
		{
			return true;
		}
		RoleBattleViewInfo value = RoleBattleViewInfo.Value;
		return value.TopButtonVisible;
	}

	public float GetElementAttributePercent()
	{
		if (RoleElementComponent == null)
		{
			return 0f;
		}
		float roleElementEnergy = RoleElementComponent.RoleElementEnergy;
		float roleElementEnergyMax = RoleElementComponent.RoleElementEnergyMax;
		if (roleElementEnergyMax <= 0f)
		{
			return 0f;
		}
		return roleElementEnergy / roleElementEnergyMax;
	}

	public bool IsPhantom()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable roleConfig = ref RoleConfig;
		if (!roleConfig.HasValue)
		{
			return false;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.RoleType == 2;
	}

	public bool CanUseUltraSkill()
	{
		if (CheckEnergyTag)
		{
			return HasEnergyTag;
		}
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent == null)
		{
			return false;
		}
		float currentValue = attributeComponent.GetCurrentValue((EAttributeType)60);
		float currentValue2 = attributeComponent.GetCurrentValue((EAttributeType)59);
		return currentValue >= currentValue2;
	}

	public void SetHasEnergyTag(bool tagExist)
	{
		if (HasEnergyTag != tagExist)
		{
			HasEnergyTag = tagExist;
			EventSystem.Instance.Emit(EEventName.BattleUiEnergyChanged, EntityHandle.Id);
		}
	}

	public void SetOverrideRoleHeadIcon(string? headIconPath)
	{
		OverrideRoleHeadIcon = headIconPath;
		EventSystem.Instance.Emit(EEventName.BattleUiRoleHeadChanged, EntityHandle.Id);
	}
}
