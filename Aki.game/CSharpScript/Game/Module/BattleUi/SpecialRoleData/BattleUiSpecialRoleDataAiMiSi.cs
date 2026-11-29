using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataAiMiSi : BattleUiSpecialRoleDataBase
{
	private static readonly int MechanicalTag = GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"];

	private bool IsAutonomousProxy;

	private bool HasStrengthItem;

	private bool HasMechanicalTag;

	protected override void OnInit()
	{
		IsAutonomousProxy = RoleData?.ActorComp?.IsAutonomousProxy == true;
		if (IsAutonomousProxy)
		{
			int count = BattleUiModel.Instance.GetCount(EBattleUiCountType.AimisiRoleCount) + 1;
			BattleUiModel.Instance.SetCount(EBattleUiCountType.AimisiRoleCount, count);
			HudUnitController.Instance.TryCreateHud(EHudUnitType.AiMiSiHud);
			RoleData?.ListenForTagSignificantChanged(MechanicalTag, OnMechanicalTagChanged, checkExistImmediately: true);
			if (!HudUnitController.Instance.GetIsInitHud())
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
			HasMechanicalTag = false;
			RefreshStrengthItem();
			IsAutonomousProxy = false;
			int num = Math.Max(BattleUiModel.Instance.GetCount(EBattleUiCountType.AimisiRoleCount) - 1, 0);
			BattleUiModel.Instance.SetCount(EBattleUiCountType.AimisiRoleCount, num);
			if (num <= 0)
			{
				HudUnitController.Instance.TryDestroyHud(EHudUnitType.AiMiSiHud);
			}
		}
	}

	private void OnHudInited()
	{
		RefreshStrengthItem();
	}

	public override void OnChangeRole(bool isCurEntity)
	{
		if (IsAutonomousProxy)
		{
			RefreshStrengthItem();
		}
	}

	private void OnMechanicalTagChanged(int tagId, bool tagExist)
	{
		if (IsAutonomousProxy)
		{
			HasMechanicalTag = tagExist;
			RefreshStrengthItem();
		}
	}

	private void RefreshStrengthItem()
	{
		if (HudUnitManager.Instance.GetIsInitHud())
		{
			BattleUiRoleData? roleData = RoleData;
			if (roleData == null || !roleData.IsCurEntity || !HasMechanicalTag)
			{
				RemoveStrengthItem();
			}
			else
			{
				AddStrengthItem();
			}
		}
	}

	private void AddStrengthItem()
	{
		if (!HasStrengthItem)
		{
			HasStrengthItem = true;
			EventSystem.Instance.Emit(EEventName.AddStrengthItem, EStrengthItemType.StrengthForAimisi);
		}
	}

	private void RemoveStrengthItem()
	{
		if (HasStrengthItem)
		{
			HasStrengthItem = false;
			EventSystem.Instance.Emit(EEventName.RemoveStrengthItem, EStrengthItemType.StrengthForAimisi);
		}
	}
}
