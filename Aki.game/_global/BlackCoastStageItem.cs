using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BlackCoastStageItem : GridProxyAbstract<BlackCoastStageInfo>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int PanelNormal = 1;

		public const int TextProgress = 2;

		public const int FinishedTick = 3;

		public const int PanelLock = 4;

		public const int TextLockProgress = 5;

		public const int TextLock = 6;

		public const int Name = 7;

		public const int RedDot = 8;

		public const int UnlockStage1 = 9;

		public const int UnlockStage2 = 10;

		public const int UnlockStage3 = 11;

		public const int TextureLock = 12;
	}

	private BlackCoastStageInfo? Data;

	public Func<int, bool>? NewFlagRedDot;

	public Action<int>? OpenTaskView;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITextureTransitionComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(BlackCoastStageInfo stageInfo, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Data = stageInfo;
		BlackCoastThemeStageRe value = ActivityBlackCoastConfig.Instance.GetStageConfig(Data.StageId).Value;
		RefreshState(stageInfo.StageState, value);
		RefreshText(stageInfo.StageState, value);
		RefreshRedDot();
	}

	private void RefreshState(EStageState state, BlackCoastThemeStageRe config)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EStageState.Lock;
		bool flag2 = state == EStageState.Active;
		bool flag3 = state == EStageState.Finished;
		GetItem(1).SetUIActive(flag2 | flag3);
		GetItem(4).SetUIActive(flag);
		GetItem(3).SetUIActive(flag3);
		((UUIItem)GetText(2)).SetUIActive(flag2);
		if (flag)
		{
			UUITextureTransitionComponent uiTextureTransitionComponent = GetUiTextureTransitionComponent(12);
			SetTextureTransitionByPath(config.TextureNormal, uiTextureTransitionComponent, (EUISelectableSelectionState)5);
			return;
		}
		UUIItem[] array = new UUIItem[3]
		{
			GetItem(9),
			GetItem(10),
			GetItem(11)
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetUIActive(Data.Index == i);
		}
	}

	private void RefreshText(EStageState state, BlackCoastThemeStageRe config)
	{
		if (state == EStageState.Active)
		{
			int taskProgress = Data.GetTaskProgress();
			GetText(2).SetText(taskProgress + "%", true);
		}
		if (state == EStageState.Lock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), Data.GetLockConditionText());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), config.Title);
	}

	private void RefreshRedDot()
	{
		bool flag = NewFlagRedDot?.Invoke(Data.StageId) ?? false;
		GetItem(8).SetUIActive(Data.GetRewardState() | flag);
	}

	private void OnClick()
	{
		if (Data != null)
		{
			if (Data.IsUnlock)
			{
				OpenTaskView?.Invoke(Data.StageId);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(Data.GetLockConditionText());
			}
		}
	}
}
