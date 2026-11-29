using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;

public class AiMiSiHudHandle : HudUnitHandleBase
{
	private AiMiSiHudUnit? HudUnit;

	private BattleUiRoleData? RoleData;

	private BaseTagComponent? TagComponent;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly AiMiSiHudData Data = new AiMiSiHudData();

	protected override void OnInitialize()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		RefreshCurRole();
		UniTaskExtensions.ContinueWith<AiMiSiHudUnit>(NewHudUnit<AiMiSiHudUnit>(typeof(AiMiSiHudUnit), "UiItem_AimisiHUD", showAfterCreate: false), (Action<AiMiSiHudUnit>)((AiMiSiHudUnit aimUnit) =>
		{
			HudUnit = aimUnit;
			if (HudUnit != null)
			{
				HudUnit.InitData(Data);
				RefreshHudVisible();
				RefreshSprintAttribute();
				RefreshHp();
			}
		}));
	}

	protected override void OnDestroyed()
	{
		if (HudUnit != null)
		{
			DestroyHudUnit(HudUnit);
			HudUnit = null;
		}
		ClearCurRoleData();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		RefreshCurRole();
		RefreshHudVisible();
		RefreshSprintAttribute();
		RefreshHp();
	}

	private void RefreshCurRole()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			ref Nullable roleConfig = ref curRoleData.RoleConfig;
			if (roleConfig.HasValue)
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				if (valueOrDefault.Id == 1210)
				{
					ClearCurRoleData();
					RoleData = curRoleData;
					TagComponent = curRoleData.GameplayTagComponent;
					Data.IsForeground = true;
					if (TagComponent != null)
					{
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"], OnMechanismTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.事件.可触发合击"], OnJointTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.事件.强化合击可释放"], OnSpecialJointTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.冲刺移动"], OnSprintTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.双模式.模式1"], OnModeTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.机制标记.悬浮贴地中标记"], OnAirTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.解锁炮大招前置条件"], OnUltraBuffTagChanged);
						ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.空冲刺能量惩罚"], OnEmptyEnduranceTagChanged);
						Data.IsMechanism = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"]);
						Data.IsJoint = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.事件.可触发合击"]);
						Data.IsSpecialJoint = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.事件.强化合击可释放"]);
						Data.IsSprint = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.冲刺移动"]);
						Data.InFight = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
						Data.IsModeOne = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.双模式.模式1"]);
						Data.InAir = !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.机制标记.悬浮贴地中标记"]);
						Data.IsUltraBuff = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.解锁炮大招前置条件"]);
						Data.EmptyEndurance = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.空冲刺能量惩罚"]);
						HudUnit?.RefreshModeIcon();
					}
					else
					{
						Data.IsMechanism = false;
						Data.IsJoint = false;
						Data.IsSpecialJoint = false;
						Data.IsSprint = false;
						Data.InFight = false;
						Data.IsModeOne = false;
						Data.InAir = false;
						Data.IsUltraBuff = false;
						Data.EmptyEndurance = false;
					}
					WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
					if (worldEntity != null && !EventSystem.Instance.HasWithTarget<HitInformation, HitContext>(worldEntity, EEventName.CharBeHitLocal, OnBeHit))
					{
						EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(worldEntity, EEventName.CharBeHitLocal, OnBeHit);
					}
					BaseAttributeComponent? baseAttributeComponent = RoleData?.AttributeComponent;
					baseAttributeComponent?.AddListener((EAttributeType)45, OnSprintAttributeChanged);
					baseAttributeComponent?.AddListener((EAttributeType)44, OnSprintAttributeChanged);
					baseAttributeComponent?.AddListener((EAttributeType)3, OnHpChanged);
					baseAttributeComponent?.AddListener((EAttributeType)2, OnHpChanged);
					HudUnit?.MarkDataDirty();
					return;
				}
			}
		}
		ClearCurRoleData();
		Data.IsForeground = false;
		HudUnit?.MarkDataDirty();
	}

	private void ClearCurRoleData()
	{
		if (RoleData != null)
		{
			WorldEntity worldEntity = RoleData.EntityHandle?.Entity;
			if (worldEntity != null)
			{
				EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(worldEntity, EEventName.CharBeHitLocal, OnBeHit);
			}
			BaseAttributeComponent? attributeComponent = RoleData.AttributeComponent;
			attributeComponent?.RemoveListener((EAttributeType)45, OnSprintAttributeChanged);
			attributeComponent?.RemoveListener((EAttributeType)44, OnSprintAttributeChanged);
			attributeComponent?.RemoveListener((EAttributeType)3, OnHpChanged);
			attributeComponent?.RemoveListener((EAttributeType)2, OnHpChanged);
			RoleData = null;
		}
		TagComponent = null;
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	private void RefreshHudVisible()
	{
		HudUnit?.SetTargetVisible(RoleData != null);
	}

	private void OnMechanismTagChanged(int tagId, bool tagExist)
	{
		Data.IsMechanism = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnJointTagChanged(int tagId, bool tagExist)
	{
		Data.IsJoint = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnSpecialJointTagChanged(int tagId, bool tagExist)
	{
		Data.IsSpecialJoint = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnSprintTagChanged(int tagId, bool tagExist)
	{
		Data.IsSprint = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnFightTagChanged(int tagId, bool tagExist)
	{
		Data.InFight = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnModeTagChanged(int tagId, bool tagExist)
	{
		Data.IsModeOne = tagExist;
		HudUnit?.RefreshModeIcon();
	}

	private void OnAirTagChanged(int tagId, bool tagExist)
	{
		Data.InAir = !tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnUltraBuffTagChanged(int tagId, bool tagExist)
	{
		Data.IsUltraBuff = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnEmptyEnduranceTagChanged(int tagId, bool tagExist)
	{
		Data.EmptyEndurance = tagExist;
		HudUnit?.MarkDataDirty();
	}

	private void OnBeHit(HitInformation hitData, HitContext hitContext)
	{
		HudUnit?.OnHurt();
	}

	private void OnSprintAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshSprintAttribute();
	}

	private void OnHpChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshHp();
	}

	private void RefreshSprintAttribute()
	{
		if (HudUnit == null)
		{
			return;
		}
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		if (baseAttributeComponent != null)
		{
			float enduranceProgress = 0f;
			float currentValue = baseAttributeComponent.GetCurrentValue((EAttributeType)45);
			float currentValue2 = baseAttributeComponent.GetCurrentValue((EAttributeType)44);
			if (currentValue2 > 0f)
			{
				enduranceProgress = currentValue / currentValue2;
			}
			HudUnit.SetEnduranceProgress(enduranceProgress);
		}
	}

	private void RefreshHp()
	{
		if (HudUnit == null)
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
		HudUnit.SetHpPercent(hpPercent);
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		if (TagComponent != null)
		{
			ITagTask tagTask = TagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke);
			if (tagTask != null)
			{
				TagTaskList.Add(tagTask);
			}
		}
	}

	public override void OnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (HudUnit != null && last != now && ((int)last == 5 || (int)now == 5))
		{
			HudUnit.RefreshKeyNode();
			HudUnit.RefreshRotateMachineSpeed();
		}
	}
}
