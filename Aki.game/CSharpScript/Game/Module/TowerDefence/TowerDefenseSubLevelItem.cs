using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseSubLevelItem : GridProxyAbstract<TowerDefenseSubLevelData>
{
	private class ESubLevelItemComponent
	{
		public const int Toggle = 0;

		public const int NormalPnl = 1;

		public const int DifficultPnl = 2;

		public const int TitleTxt = 3;

		public const int DescTxt = 4;

		public const int LockPnl = 5;

		public const int FinishPnl = 6;

		public const int RedDotItem = 7;

		public const int TitleTransition = 8;

		public const int DescTransition = 9;
	}

	private const string SubNormalTitleUncheckedColor = "adc2cd";

	private const string SubNormalTitleCheckedColor = "182b34";

	private const string SubNormalDescUncheckedColor = "5d6e77";

	private const string SubNormalDescCheckedColor = "182b34";

	private const string SubHardTitleUncheckedColor = "dad1cc";

	private const string SubHardTitleCheckedColor = "dad1cc";

	private const string SubHardDescUncheckedColor = "dad1cc7f";

	private const string SubHardDescCheckedColor = "dad1cc7f";

	private TowerDefenseSubLevelData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggleTextTransition));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggleTextTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
		}
	}

	public override void Refresh(TowerDefenseSubLevelData data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(data.StageId);
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		bool flag = value.Difficulty == 1;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), flag ? "TowerDefence_DifficultyNormal" : "TowerDefence_DifficultyHard");
		bool flag2 = TowerDefenseController.Instance.CheckStageUnlockById(data.StageId);
		bool flag3 = TowerDefenseController.Instance.CheckStagePassedById(data.StageId);
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!flag2);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(flag2 & flag3);
		}
		int num;
		if (!towerDefenseConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			value = towerDefenseConfigById.Value;
			num = value.InstanceId;
		}
		int instanceId = num;
		UUIItem? item5 = GetItem(7);
		if (item5 != null)
		{
			item5.SetUIActive(TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId));
		}
		UUIText text = GetText(4);
		if (text != null)
		{
			if (!flag)
			{
				RefreshHardSubDescText(text, flag2, flag3);
			}
			else if (flag2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "TowerDefence_GPint", new _003C_003Ez__ReadOnlySingleElementList<object>(TowerDefenseController.Instance.GetRecordByStageId(data.StageId)));
			}
			else
			{
				ITowerDefenseLockedHint towerDefenseLockedHint = TowerDefenseController.Instance.BuildStageLockedHintById(data.StageId);
				if (towerDefenseLockedHint != null)
				{
					if (towerDefenseLockedHint.Args != null)
					{
						LguiUtil.Instance.SetLocalTextNew(text, towerDefenseLockedHint.TextId, towerDefenseLockedHint.Args);
					}
					else
					{
						LguiUtil.Instance.SetLocalTextNew(text, towerDefenseLockedHint.TextId);
					}
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(text, "TowerDefence_SubLevelLocked");
				}
			}
		}
		RefreshTransitionColors(flag);
		RefreshSelectionVisual();
	}

	private void RefreshHardSubDescText(UUIText descTxt, bool unlocked, bool passed)
	{
		if (!unlocked)
		{
			LguiUtil.Instance.SetLocalTextNew(descTxt, "TowerDefence_SubLevelLocked");
		}
		else if (passed)
		{
			LguiUtil.Instance.SetLocalTextNew(descTxt, "TowerDefence_SubLevelPassed");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(descTxt, "TowerDefence_SubLevelUnpassed");
		}
	}

	private void RefreshTransitionColors(bool isNormal)
	{
		UUIExtendToggleTextTransition uiExtendToggleTextTransition = GetUiExtendToggleTextTransition(8);
		if (uiExtendToggleTextTransition != null)
		{
			SetTextTransitionColor(uiExtendToggleTextTransition, isNormal ? "adc2cd" : "dad1cc", isNormal ? "182b34" : "dad1cc");
		}
		UUIExtendToggleTextTransition uiExtendToggleTextTransition2 = GetUiExtendToggleTextTransition(9);
		if (uiExtendToggleTextTransition2 != null)
		{
			SetTextTransitionColor(uiExtendToggleTextTransition2, isNormal ? "5d6e77" : "dad1cc7f", isNormal ? "182b34" : "dad1cc7f");
		}
	}

	private void SetTextTransitionColor(UUIExtendToggleTextTransition transition, string uncheckedHex, string checkedHex)
	{
		FExtendToggleTextTransitionState transitionState = transition.TransitionState;
		transitionState.UnCheckUnHoverState = BuildTextStateColor(transitionState.UnCheckUnHoverState, uncheckedHex);
		transitionState.UnCheckHoverState = BuildTextStateColor(transitionState.UnCheckHoverState, uncheckedHex);
		transitionState.UnCheckPressedState = BuildTextStateColor(transitionState.UnCheckPressedState, uncheckedHex);
		transitionState.CheckUnHoverState = BuildTextStateColor(transitionState.CheckUnHoverState, checkedHex);
		transitionState.CheckHoverState = BuildTextStateColor(transitionState.CheckHoverState, checkedHex);
		transitionState.CheckPressedState = BuildTextStateColor(transitionState.CheckPressedState, checkedHex);
		transition.TransitionState = transitionState;
	}

	private FTextTransitionInfoOfState BuildTextStateColor(FTextTransitionInfoOfState state, string hex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		state.bSetFontColor = true;
		state.FontColor = FColor.FromHex(hex);
		return state;
	}

	public void RefreshSelectionVisual()
	{
		if (Data == null)
		{
			return;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (!TowerDefenseController.Instance.CheckStageSelectableById(Data.StageId))
		{
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
			}
			return;
		}
		bool flag = Data.IsSelectedGetter(Data.StageId);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
		}
	}

	public void RefreshRedDot()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(Data.StageId);
			int num;
			if (!towerDefenseConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				TowerDefenceInstance value = towerDefenseConfigById.Value;
				num = value.InstanceId;
			}
			int instanceId = num;
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId));
			}
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		if (Data == null)
		{
			return;
		}
		if (!TowerDefenseController.Instance.CheckStageSelectableById(Data.StageId))
		{
			RefreshSelectionVisual();
		}
		else if (Data.IsSelectedGetter(Data.StageId))
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
		}
		else
		{
			Data.OnClickCb(Data.StageId);
		}
	}

	private bool OnCanExecuteChange()
	{
		if (Data != null)
		{
			return TowerDefenseController.Instance.CheckStageSelectableById(Data.StageId);
		}
		return false;
	}

	private void OnUndeterminedClicked()
	{
		if (Data != null && !TowerDefenseController.Instance.CheckStageSelectableById(Data.StageId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefence_LevelLocked");
		}
	}
}
