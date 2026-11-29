using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseLevelItem : GridProxyAbstract<TowerDefenseGroupData>
{
	private class ELevelItemComponent
	{
		public const int Toggle = 0;

		public const int NormalPnl = 1;

		public const int DifficultPnl = 2;

		public const int IndexIconPnl = 3;

		public const int IndexIconTex = 4;

		public const int TitleTxt = 5;

		public const int DescTxt = 6;

		public const int DropdownPnl = 7;

		public const int LockPnl = 8;

		public const int FinishPnl = 9;

		public const int RedDotItem = 10;

		public const int SubLevelLayout = 11;

		public const int SubLevelItem = 12;

		public const int IndexIconTransition = 13;

		public const int TitleTransition = 14;

		public const int DescTransition = 15;

		public const int BossIndexTex = 16;

		public const int BossIndexIconTransition = 17;
	}

	private const string NormalIndexUncheckedColor = "a6bdca";

	private const string NormalIndexCheckedColor = "182b34";

	private const string NormalTitleUncheckedColor = "adc2cd";

	private const string NormalTitleCheckedColor = "182b34";

	private const string NormalDescUncheckedColor = "5d6e77";

	private const string NormalDescCheckedColor = "6a7b84";

	private const string HardIndexUncheckedColor = "e9d7da";

	private const string HardIndexCheckedColor = "e9d7da";

	private const string HardTitleUncheckedColor = "ddc7cb";

	private const string HardTitleCheckedColor = "ffffff";

	private const string HardDescUncheckedColor = "dfe8ec66";

	private const string HardDescCheckedColor = "ffffff7f";

	private GenericLayout<TowerDefenseSubLevelItem, TowerDefenseSubLevelData>? SubLayout;

	private bool CanExpand;

	private bool IsBossRush;

	private bool Expanded;

	private TowerDefenseGroupData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggleTextTransition));
		num2++;
		span[num2] = (15, typeof(UUIExtendToggleTextTransition));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIExtendToggleTextureTransition));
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

	public override void Refresh(TowerDefenseGroupData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshGroupInfo(data);
		if (IsBossRush)
		{
			SetSubLayoutActive(active: false);
			RefreshSelectionVisual();
			return;
		}
		if (SubLayout == null)
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(11);
			Func<TowerDefenseSubLevelItem> gridProxyCreateFunction = () => new TowerDefenseSubLevelItem();
			AActor owner = ((UActorComponent)GetItem(12)).GetOwner();
			SubLayout = new GenericLayout<TowerDefenseSubLevelItem, TowerDefenseSubLevelData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
		SubLayout.RefreshByData(BuildSubDataList(data));
		Expanded = IsGroupSelected();
		RefreshSelectionVisual();
	}

	public void RefreshSelectionVisual()
	{
		bool flag = IsGroupLocked();
		bool flag2 = IsGroupSelected();
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (IsBossRush)
		{
			if (flag)
			{
				if (extendToggle != null)
				{
					extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
				}
			}
			else if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(flag2 ? 1 : 0), false, false, false);
			}
			return;
		}
		if (!flag2)
		{
			Expanded = false;
		}
		if (flag)
		{
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
			}
		}
		else if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)((flag2 && Expanded) ? 1 : 0), false, false, false);
		}
		SetSubLayoutActive(flag2 && Expanded);
		if (SubLayout == null)
		{
			return;
		}
		foreach (TowerDefenseSubLevelItem layoutItem in SubLayout.GetLayoutItemList())
		{
			layoutItem.RefreshSelectionVisual();
		}
	}

	public void RefreshRedDot()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		bool uIActive = false;
		foreach (int subStageId in Data.SubStageIds)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(subStageId);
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
			if (TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId))
			{
				uIActive = true;
				break;
			}
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		if (SubLayout == null)
		{
			return;
		}
		foreach (TowerDefenseSubLevelItem layoutItem in SubLayout.GetLayoutItemList())
		{
			layoutItem.RefreshRedDot();
		}
	}

	private bool IsGroupLocked()
	{
		if (Data == null)
		{
			return true;
		}
		bool flag = false;
		foreach (int subStageId in Data.SubStageIds)
		{
			if (TowerDefenseController.Instance.CheckStageUnlockById(subStageId))
			{
				flag = true;
				break;
			}
		}
		return !flag;
	}

	private bool IsGroupSelected()
	{
		if (Data == null)
		{
			return false;
		}
		bool result = false;
		foreach (int subStageId in Data.SubStageIds)
		{
			if (Data.IsSelectedGetter(subStageId))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void RefreshOnTick()
	{
		if (Data == null || IsBossRush)
		{
			return;
		}
		List<int> subStageIds = Data.SubStageIds;
		bool flag = false;
		foreach (int item in subStageIds)
		{
			if (TowerDefenseController.Instance.CheckStageUnlockById(item))
			{
				flag = true;
				break;
			}
		}
		if (flag != CanExpand)
		{
			Refresh(Data, isSelected: false, 0);
		}
		else if (!flag)
		{
			RefreshDescText(subStageIds, anyUnlock: false);
		}
	}

	private void RefreshGroupInfo(TowerDefenseGroupData data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		List<int> subStageIds = data.SubStageIds;
		int isBossRush;
		if (subStageIds.Count > 0)
		{
			TowerDefenceInstance value = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(subStageIds[0]).Value;
			isBossRush = (value.BossRush ? 1 : 0);
		}
		else
		{
			isBossRush = 0;
		}
		IsBossRush = (byte)isBossRush != 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!IsBossRush);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(IsBossRush);
		}
		Nullable titleConfig = InstanceDungeonConfig.Instance.GetTitleConfig(data.GroupId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		string textStringId;
		if (!titleConfig.HasValue)
		{
			textStringId = "";
		}
		else
		{
			InstanceDungeonTitle value2 = titleConfig.Value;
			textStringId = value2.CommonText;
		}
		instance.SetLocalTextNew(text, textStringId);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(BuildRomeTextureName(DisplayIndex + 1));
		UUITexture texture = GetTexture(4);
		UUITexture texture2 = GetTexture(16);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!IsBossRush);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(IsBossRush);
		}
		TrySetTextureByPath(resourcePath, IsBossRush ? texture2 : texture);
		RefreshTransitionColors();
		if (IsBossRush)
		{
			RefreshBossRushGroupInfo(subStageIds[0]);
		}
		else
		{
			RefreshNormalGroupInfo(subStageIds);
		}
	}

	private void RefreshTransitionColors()
	{
		bool isBossRush = IsBossRush;
		UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = GetUiExtendToggleTextureTransition(isBossRush ? 17 : 13);
		if (uiExtendToggleTextureTransition != null)
		{
			SetTextureTransitionColor(uiExtendToggleTextureTransition, isBossRush ? "e9d7da" : "a6bdca", isBossRush ? "e9d7da" : "182b34");
		}
		UUIExtendToggleTextTransition uiExtendToggleTextTransition = GetUiExtendToggleTextTransition(14);
		if (uiExtendToggleTextTransition != null)
		{
			SetTextTransitionColor(uiExtendToggleTextTransition, isBossRush ? "ddc7cb" : "adc2cd", isBossRush ? "ffffff" : "182b34");
		}
		UUIExtendToggleTextTransition uiExtendToggleTextTransition2 = GetUiExtendToggleTextTransition(15);
		if (uiExtendToggleTextTransition2 != null)
		{
			SetTextTransitionColor(uiExtendToggleTextTransition2, isBossRush ? "dfe8ec66" : "5d6e77", isBossRush ? "ffffff7f" : "6a7b84");
		}
	}

	private void SetTextureTransitionColor(UUIExtendToggleTextureTransition transition, string uncheckedHex, string checkedHex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		FExtendToggleColorTransition transitionColors = transition.TransitionColors;
		FColor val = FColor.FromHex(uncheckedHex);
		FColor val2 = FColor.FromHex(checkedHex);
		transitionColors.UnCheckedUnHoverColor = val;
		transitionColors.UnCheckedHoverColor = val;
		transitionColors.UnCheckedPressedColor = val;
		transitionColors.CheckedUnHoverColor = val2;
		transitionColors.CheckedHoverColor = val2;
		transitionColors.CheckedPressedColor = val2;
		transition.TransitionColors = transitionColors;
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

	private void RefreshNormalGroupInfo(List<int> ids)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (int id in ids)
		{
			if (TowerDefenseController.Instance.CheckStageUnlockById(id))
			{
				flag = true;
				break;
			}
		}
		bool uIActive = false;
		foreach (int id2 in ids)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(id2);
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
			if (TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId))
			{
				uIActive = true;
				break;
			}
		}
		CanExpand = flag;
		bool flag2 = !flag;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(!flag2);
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(uIActive);
		}
		RefreshDescText(ids, flag);
	}

	private void RefreshBossRushGroupInfo(int stageId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CanExpand = false;
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(stageId);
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
		bool flag = TowerDefenseController.Instance.CheckStageUnlockById(stageId);
		bool uIActive = TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(uIActive);
		}
		UUIText text = GetText(6);
		if (text == null)
		{
			return;
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "TowerDefence_GPint", new _003C_003Ez__ReadOnlySingleElementList<object>(TowerDefenseController.Instance.GetRecordByStageId(stageId)));
			return;
		}
		ITowerDefenseLockedHint towerDefenseLockedHint = TowerDefenseController.Instance.BuildStageLockedHintById(stageId);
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
			LguiUtil.Instance.SetLocalTextNew(text, "TowerDefence_Lcok_TipsText");
		}
	}

	private void RefreshDescText(List<int> ids, bool anyUnlock)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(6);
		if (text == null)
		{
			return;
		}
		if (anyUnlock)
		{
			int num = 0;
			foreach (int id in ids)
			{
				if (TowerDefenseController.Instance.CheckStagePassedById(id))
				{
					num++;
				}
			}
			text.SetText($"{num}/{ids.Count}", true);
			return;
		}
		int num2 = 0;
		if (ids.Count > 0)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(ids[0]);
			int num3;
			if (!towerDefenseConfigById.HasValue)
			{
				num3 = 0;
			}
			else
			{
				TowerDefenceInstance value = towerDefenseConfigById.Value;
				num3 = value.InstanceId;
			}
			num2 = num3;
		}
		string text2 = ((num2 > 0) ? TowerDefenseController.Instance.BuildInstanceCountDownText(num2) : null);
		text.SetText(text2 ?? "", true);
	}

	private static string BuildRomeTextureName(int index)
	{
		int num = Math.Max(1, index);
		string text = ((num < 10) ? $"0{num}" : $"{num}");
		return "T_ComRomeText_" + text;
	}

	private List<TowerDefenseSubLevelData> BuildSubDataList(TowerDefenseGroupData group)
	{
		List<TowerDefenseSubLevelData> list = new List<TowerDefenseSubLevelData>();
		foreach (int subStageId in group.SubStageIds)
		{
			TowerDefenseSubLevelData towerDefenseSubLevelData = new TowerDefenseSubLevelData();
			towerDefenseSubLevelData.StageId = subStageId;
			towerDefenseSubLevelData.OnClickCb = group.OnClickSubLevel;
			towerDefenseSubLevelData.IsSelectedGetter = group.IsSelectedGetter;
			list.Add(towerDefenseSubLevelData);
		}
		return list;
	}

	private void OnClickToggle(EToggleState state)
	{
		if (IsGroupLocked())
		{
			RefreshSelectionVisual();
			return;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (IsBossRush)
		{
			if (IsGroupSelected())
			{
				if (extendToggle != null)
				{
					extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
				}
				return;
			}
			int num = ((Data != null && Data.SubStageIds.Count > 0) ? Data.SubStageIds[0] : 0);
			if (num > 0)
			{
				Data.OnClickSubLevel(num);
			}
		}
		else if (IsGroupSelected())
		{
			Expanded = !Expanded;
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(Expanded ? 1 : 0), false, false, false);
			}
			SetSubLayoutActive(Expanded);
		}
		else
		{
			Expanded = true;
			int num2 = PickDefaultSubInstance();
			if (num2 > 0)
			{
				Data.OnClickSubLevel(num2);
			}
		}
	}

	private int PickDefaultSubInstance()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return 0;
		}
		List<int> subStageIds = Data.SubStageIds;
		foreach (int item in subStageIds)
		{
			TowerDefenceInstance value = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item).Value;
			if (value.Difficulty == 1)
			{
				return item;
			}
		}
		if (subStageIds.Count <= 0)
		{
			return 0;
		}
		return subStageIds[0];
	}

	private bool OnCanExecuteChange()
	{
		return !IsGroupLocked();
	}

	private void OnUndeterminedClicked()
	{
		if (IsGroupLocked())
		{
			string textId = (IsBossRush ? "TowerDefence_Lcok_TipsText" : "TowerDefence_LevelLocked");
			ScrollingTipsController.Instance.ShowTipsByTextId(textId);
		}
	}

	private void SetSubLayoutActive(bool active)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(11);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}
}
