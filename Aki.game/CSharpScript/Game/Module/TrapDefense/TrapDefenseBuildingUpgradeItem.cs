using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingUpgradeItem : UiPanelBase
{
	private class EBtnUpgrade
	{
		public const int BtnUpgrade = 0;

		public const int TxtCost = 1;

		public const int TxtConfirm = 2;

		public const int PanelLockLayout = 3;

		public const int PanelMaxLayout = 4;

		public const int RedDot = 5;

		public const int BtnJump = 6;

		public const int TxtLock = 7;
	}

	public Action OnClickCb;

	private TrapDefenseBuildingDevelopItemData Data;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		num++;
		span2[num] = (6, new Action(OnClickJump));
		BtnBindInfo = list2;
	}

	public bool RefreshButton(TrapDefenseBuildingDevelopItemData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool flag = TrapDefenseModel.Instance.ViewModelBuildingDevelop.CurRecommendLevel != null;
		bool isUnlock = Data.GetIsUnlock();
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(isUnlock || !flag);
		bool isMaxLevel = data.GetIsMaxLevel(needCur: false);
		bool flag2 = data.GetIsMaxLevel(needCur: true) && !isMaxLevel;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.GetIsUnlock() && !data.GetIsMaxLevel(needCur: true));
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!data.GetIsUnlock() | flag2);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(data.GetIsUnlock() & isMaxLevel);
		}
		int upgradeCost = data.GetUpgradeCost();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(upgradeCost.ToString(), true);
		}
		if (!data.GetIsUnlock() || data.GetIsMaxLevel(needCur: true))
		{
			if (!data.GetIsUnlock())
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(7), "TowerDefense_Building_BdLock_Text");
			}
			else if (flag2)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(7), "TowerDefense_Building_CurMax_Text");
			}
			return false;
		}
		int remainPoints = TrapDefenseModel.Instance.ViewModelBuildingDevelop.RemainPoints;
		bool flag3 = upgradeCost <= remainPoints;
		UUIText text2 = GetText(1);
		bool flag4 = !flag3;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag4, ref val);
		UUIText text3 = GetText(2);
		bool flag5 = !flag3;
		val = ((UUIItem)text3).changeColor;
		((UUIItem)text3).SetChangeColor(flag5, ref val);
		return flag3;
	}

	private void OnClicked()
	{
		if (OnClickCb != null)
		{
			OnClickCb();
		}
	}

	private void OnClickJump()
	{
		if (!Data.GetIsUnlock())
		{
			int? num = null;
			num = ((!Data.IsBuilding) ? DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)TrapDefenseModel.Instance.ViewModelBuildingDevelop.LevelUnlockAuxiliary, Data.GetDataType()) : DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)TrapDefenseModel.Instance.ViewModelBuildingDevelop.LevelUnlockBuilding, Data.GetDataType()));
			if (!num.HasValue || num == 0)
			{
				return;
			}
			TrapDefenseModel.Instance.LevelDataFromIdMap.TryGetValue(num.Value, out TrapDefenseLevelData value);
			if (value == null)
			{
				return;
			}
			if (value.Config.ModeType == 1)
			{
				TrapDefenseModel.Instance.OpenViewMainLevelMode(num.Value, (ETrapDefenseDifficultyLevel)value.Config.Difficulty);
			}
			else
			{
				TrapDefenseModel.Instance.OpenViewRougeLevelMode(num.Value);
			}
		}
		if (Data.GetIsMaxLevel(needCur: true) || Data.GetIsMaxLevel(needCur: false))
		{
			ETrapDefenseTalentFuncType value2 = (Data.IsBuilding ? ETrapDefenseTalentFuncType.MachineLevelLimitIncrease : ETrapDefenseTalentFuncType.AuxiliaryLevelLimitIncrease);
			ITrapDefenseTalentTreeViewParam param = new TrapDefenseTalentTreeViewParam
			{
				TalentFuncType = value2
			};
			TrapDefenseModel.Instance.OpenViewTalentTree(param);
		}
	}
}
