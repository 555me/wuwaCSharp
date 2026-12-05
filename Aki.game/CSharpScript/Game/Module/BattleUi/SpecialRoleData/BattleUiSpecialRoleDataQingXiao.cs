using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataQingXiao : BattleUiSpecialRoleDataBase
{
	private bool IsAutonomousProxy;

	private bool HasFlyItem;

	private bool HasFlyItemTag;

	protected override void OnInit()
	{
		IsAutonomousProxy = RoleData?.ActorComp?.IsAutonomousProxy == true;
		if (IsAutonomousProxy)
		{
			RoleData?.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.御剑飞行能量.显示"], OnFlyStrengthTagChanged, checkExistImmediately: true);
			if (!HudUnitManager.Instance.GetIsInitHud())
			{
				EventSystem.Instance.Add(EEventName.HudInited, (Action)OnHudInited);
			}
		}
	}

	protected override void OnClear()
	{
		if (IsAutonomousProxy)
		{
			if (EventSystem.Instance.Has(EEventName.HudInited, OnHudInited))
			{
				EventSystem.Instance.Remove(EEventName.HudInited, (Action)OnHudInited);
			}
			HasFlyItemTag = false;
			RefreshFlyItem();
			IsAutonomousProxy = false;
		}
	}

	private void OnHudInited()
	{
		RefreshFlyItem();
	}

	public override void OnChangeRole(bool isCurEntity)
	{
		if (IsAutonomousProxy)
		{
			RefreshFlyItem();
		}
	}

	private void OnFlyStrengthTagChanged(int tagId, bool tagExist)
	{
		if (IsAutonomousProxy)
		{
			HasFlyItemTag = tagExist;
			RefreshFlyItem();
		}
	}

	private void RefreshFlyItem()
	{
		if (HudUnitManager.Instance.GetIsInitHud())
		{
			BattleUiRoleData? roleData = RoleData;
			if (roleData == null || !roleData.IsCurEntity || !HasFlyItemTag)
			{
				RemoveFlyItem();
			}
			else
			{
				AddFlyItem();
			}
		}
	}

	private void AddFlyItem()
	{
		if (!HasFlyItem)
		{
			HasFlyItem = true;
			EventSystem.Instance.Emit(EEventName.AddStrengthItem, EStrengthItemType.QingXiaoFly);
		}
	}

	private void RemoveFlyItem()
	{
		if (HasFlyItem)
		{
			HasFlyItem = false;
			EventSystem.Instance.Emit(EEventName.RemoveStrengthItem, EStrengthItemType.QingXiaoFly);
		}
	}
}
