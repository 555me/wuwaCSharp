using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;

public class RaceStrengthHandle : HudUnitHandleBase
{
	protected int VisibleTagId;

	protected int SpeedUpTagId;

	protected EFormationAttributeId FormationAttributeId = EFormationAttributeId.MigrationStrength;

	protected MigrationStrengthUnit? StrengthUnit;

	protected BattleUiRoleData? RoleData;

	protected readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected bool IsVisible;

	protected bool IsSpeedUp;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		InitTagAndAttributeId();
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			RefreshRole(curRoleData);
		}
	}

	protected virtual void InitTagAndAttributeId()
	{
		FormationAttributeId = EFormationAttributeId.MigrationStrength;
		VisibleTagId = GameplayTagDefine.EGameplayTagId["关卡.滑水.专用UI"];
		SpeedUpTagId = GameplayTagDefine.EGameplayTagId["关卡.滑水.能量值不衰减"];
	}

	private void RefreshRole(BattleUiRoleData? roleData)
	{
		RemoveEntityEvents();
		if (roleData != null)
		{
			EntityHandle? entityHandle = roleData.EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				RoleData = roleData;
				StrengthUnit?.RefreshEntity(roleData);
				AddEntityEvents();
				IsVisible = RoleData.GameplayTagComponent.HasTag(VisibleTagId);
				IsSpeedUp = RoleData.GameplayTagComponent.HasTag(SpeedUpTagId);
				RefreshUnit();
				return;
			}
		}
		RoleData = null;
		StrengthUnit?.RefreshEntity(null);
		StrengthUnit?.SetVisible(bVisible: false);
	}

	private void RefreshUnit()
	{
		if (IsVisible)
		{
			TryCreateUnit();
		}
		else
		{
			StrengthUnit?.SetVisible(bVisible: false);
		}
	}

	private void TryCreateUnit()
	{
		if (StrengthUnit != null)
		{
			StrengthUnit.SetVisible(bVisible: true);
			return;
		}
		NewHudUnitWithReturn(typeof(MigrationStrengthUnit), "UiItem_EnduranceB", out StrengthUnit, showAfterCreate: false, (MigrationStrengthUnit _) =>
		{
			if (StrengthUnit != null)
			{
				StrengthUnit.InitData(4);
				StrengthUnit.RefreshEntity(RoleData);
				RefreshStrengthPercent();
			}
		});
		StrengthUnit.SetVisible(bVisible: true);
	}

	protected override void OnDestroyed()
	{
		base.OnDestroyed();
		StrengthUnit = null;
		RefreshRole(null);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.RemoveAllTargetUseKey(this);
	}

	private void AddEntityEvents()
	{
		ListenForTagAddOrRemove(VisibleTagId, OnVisibleTagChanged);
		ListenForTagAddOrRemove(SpeedUpTagId, OnSpeedUpTagChanged);
		if (RoleData?.EntityHandle != null)
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, RoleData.EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void RemoveEntityEvents()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask?.EndTask();
		}
		TagTaskList.Clear();
		if (RoleData?.EntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, RoleData?.EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		RefreshRole(BattleUiModel.Instance.GetCurRoleData());
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (RoleData?.EntityHandle == handle)
		{
			RemoveEntityEvents();
		}
	}

	private void OnVisibleTagChanged(int tagId, bool tagExist)
	{
		IsVisible = tagExist;
		RefreshUnit();
	}

	private void OnSpeedUpTagChanged(int tagId, bool tagExist)
	{
		IsSpeedUp = tagExist;
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = RoleData.GameplayTagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void RefreshStrengthPercent()
	{
		float value = FormationAttributeController.Instance.GetValue(FormationAttributeId);
		float max = FormationAttributeController.Instance.GetMax(FormationAttributeId);
		StrengthUnit.SetStrengthPercent(value, max);
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (IsVisible && StrengthUnit != null && StrengthUnit.IsShowOrShowing)
		{
			StrengthUnit.RefreshTargetPosition(delta);
			StrengthUnit.SetRecoverState(IsSpeedUp);
			RefreshStrengthPercent();
			StrengthUnit.TickRecoverAnim(delta);
		}
	}
}
