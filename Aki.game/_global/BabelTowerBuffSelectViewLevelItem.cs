using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerBuffSelectViewLevelItem : GridProxyAbstract<IBabelTowerBuffSelectViewLevelItemData>
{
	private class EBabelTowerBuffSelectViewLevelItemDefine
	{
		public const int InfoBgItem = 0;

		public const int InfoText = 1;

		public const int DoneItem = 2;

		public const int JumpToItem = 3;

		public const int OccupyBtn = 4;

		public const int JumpToBtn = 5;
	}

	private bool IsUnlock;

	private int TargetLevelId;

	private int BuffId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickJumpToBtn));
		num++;
		span2[num] = (4, new Action(OnClickOccupyBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(IBabelTowerBuffSelectViewLevelItemData data, bool isSelected, int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		TargetLevelId = data.LevelId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(data.LevelId);
		long num = (babelTowerLevelConfig.IsDifficult ? MathUtils.Instance.LongToNumber(babelTowerData.HardLevelDataMap.TryGetValue(data.LevelId, out BabelActivityLevelInfo value) ? value.UnlockTime : 0) : MathUtils.Instance.LongToNumber(babelTowerData.NormalLevelDataMap.TryGetValue(data.LevelId, out BabelActivityLevelInfo value2) ? value2.UnlockTime : 0));
		IsUnlock = num <= 0 || (double)num <= serverTimeStamp;
		BuffId = data.BuffId;
		RefreshState(data.State);
	}

	public void RefreshState(EBabelTowerBuffState state)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case EBabelTowerBuffState.Use:
			GetItem(0).SetUIActive(true);
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(false);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(true);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "BabelTowerBuffUse");
			break;
		case EBabelTowerBuffState.Lock:
		{
			GetItem(0).SetUIActive(true);
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(true);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(true);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			BabelTowerLevel babelTowerLevelConfig2 = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(TargetLevelId);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), babelTowerLevelConfig2.NameText);
			break;
		}
		case EBabelTowerBuffState.Normal:
		{
			GetItem(0).SetUIActive(true);
			GetItem(2).SetUIActive(true);
			GetItem(3).SetUIActive(false);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
			BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(TargetLevelId);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), babelTowerLevelConfig.NameText);
			break;
		}
		}
	}

	private void OnClickJumpToBtn()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnlock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerLevelUnlock");
			return;
		}
		BabelTowerModel.Instance.LevelChoseHandle = TargetLevelId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(TargetLevelId);
		if (babelTowerLevelConfig.IsDifficult)
		{
			if (UiManager.Instance.IsViewHide(EUiViewName.BabelTowerHardLevelChoseView))
			{
				UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerHardLevelChoseView);
				return;
			}
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerMainView, (bool _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelChoseView);
			});
		}
		else if (UiManager.Instance.IsViewHide(EUiViewName.BabelTowerNormalLevelChoseView))
		{
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerNormalLevelChoseView);
		}
		else
		{
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerMainView, (bool _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.BabelTowerNormalLevelChoseView);
			});
		}
	}

	private void OnClickOccupyBtn()
	{
		int buffIsUse = BabelTowerController.Instance.GetBabelTowerData().GetBuffIsUse(BuffId);
		if (buffIsUse > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.BabelTowerResetView, buffIsUse);
		}
	}
}
