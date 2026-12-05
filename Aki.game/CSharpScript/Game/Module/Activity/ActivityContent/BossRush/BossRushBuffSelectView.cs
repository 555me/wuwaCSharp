using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushBuffSelectView : UiTabViewBase
{
	private class EComponent
	{
		public const int LoopScrollView = 0;

		public const int ContentItem = 1;

		public const int SelectCountText = 2;

		public const int ConfirmButton = 3;
	}

	private BossRushTeamInfo? CurrentTeamInfo;

	private List<BuffScrollItemData>? CurrentSelectableBuffData;

	private LoopScrollView<BuffGridItem, BuffGridItemData>? LoopScrollView;

	private bool FirstRefresh = true;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsBuffMaxCountOne;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		LoopScrollView = new LoopScrollView<BuffGridItem, BuffGridItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
		GetItem(1).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		EventSystem.Instance.Emit(EEventName.OnBossRushBuffViewOpened);
	}

	private BuffGridItem CreateLoopItem()
	{
		return new BuffGridItem();
	}

	private void OnClickConfirmButton()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		List<BossRushBuffInfo> list = new List<BossRushBuffInfo>();
		int num = 1;
		foreach (BuffScrollItemData currentSelectableBuffDatum in CurrentSelectableBuffData)
		{
			if (currentSelectableBuffDatum.Selected)
			{
				BossRushBuffInfo bossRushBuffInfo = new BossRushBuffInfo();
				bossRushBuffInfo.BuffId = currentSelectableBuffDatum.BuffId;
				bossRushBuffInfo.ChangeAble = true;
				bossRushBuffInfo.State = currentSelectableBuffDatum.State;
				bossRushBuffInfo.Slot = num;
				num++;
				list.Add(bossRushBuffInfo);
			}
		}
		int currentSelectCount = GetCurrentSelectCount();
		if (currentSelectCount < CurrentTeamInfo.GetBuffMaxCount())
		{
			for (int i = currentSelectCount; i < CurrentTeamInfo.GetBuffMaxCount(); i++)
			{
				BossRushBuffInfo bossRushBuffInfo2 = ((BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Normal) ? CurrentTeamInfo.GetIndexPrepareSelectBuff(i) : CurrentTeamInfo.GetIndexPrepareSelectScoreBuff(i));
				BossRushBuffInfo bossRushBuffInfo3 = new BossRushBuffInfo();
				bossRushBuffInfo3.BuffId = 0;
				bossRushBuffInfo3.ChangeAble = bossRushBuffInfo2.ChangeAble;
				bossRushBuffInfo3.State = (BossRushBuffSelectionStatus)((bossRushBuffInfo3.BuffId != 0 || (int)bossRushBuffInfo2.State != 1) ? ((int)bossRushBuffInfo2.State) : 0);
				bossRushBuffInfo3.Slot = num;
				num++;
				list.Add(bossRushBuffInfo3);
			}
		}
		if (BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Normal)
		{
			CurrentTeamInfo.SetPrepareSelectBuff(list.ToArray());
		}
		else if (BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Powerful)
		{
			CurrentTeamInfo.SetPrepareSelectScoreBuff(list.ToArray());
		}
		EventSystem.Instance.Emit(EEventName.OnChangeBossRushBuff);
		EventSystem.Instance.Emit(EEventName.RequestChangeBossRushView, EUiTabViewName.BossRushLevelDetailView);
	}

	protected override void OnBeforeShow()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		TryShowAnimation();
		CurrentTeamInfo = BossRushModel.Instance.CurrentTeamInfo;
		CurrentSelectableBuffData = new List<BuffScrollItemData>();
		foreach (BossRushBuffInfo buffData in CurrentTeamInfo.GetOptionBuff())
		{
			BuffScrollItemData buffScrollItemData = new BuffScrollItemData();
			buffScrollItemData.BuffId = buffData.BuffId;
			buffScrollItemData.State = buffData.State;
			buffScrollItemData.Selected = ((BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Normal) ? CurrentTeamInfo.GetPrepareSelectBuff().FindIndex((BossRushBuffInfo value) => value.BuffId == buffData.BuffId) : CurrentTeamInfo.GetPrepareSelectScoreBuff().FindIndex((BossRushBuffInfo value) => value.BuffId == buffData.BuffId)) != -1;
			buffScrollItemData.SelectedAtStart = buffScrollItemData.Selected;
			buffScrollItemData.OnClickToggle = OnClickToggle;
			buffScrollItemData.CheckClickAble = CheckClickAble;
			CurrentSelectableBuffData.Add(buffScrollItemData);
		}
		RefreshScrollView(needGridAnimation: true);
		RefreshCountText();
		IsBuffMaxCountOne = CurrentTeamInfo.LevelInfo.GetMaxBuffCount() == 1;
	}

	private void TryShowAnimation()
	{
		string sequenceName = "Start";
		if (BossRushModel.Instance.PlayBackAnimation)
		{
			sequenceName = "ShowView";
		}
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
		BossRushModel.Instance.PlayBackAnimation = false;
	}

	private void OnClickToggle(BuffScrollItemData data)
	{
		if (IsBuffMaxCountOne && !data.Selected)
		{
			foreach (BuffScrollItemData currentSelectableBuffDatum in CurrentSelectableBuffData)
			{
				currentSelectableBuffDatum.Selected = false;
			}
		}
		data.Selected = !data.Selected;
		RefreshScrollView();
		RefreshCountText();
	}

	private bool CheckClickAble(BuffScrollItemData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (FirstRefresh)
		{
			return true;
		}
		if ((int)data.State != 2)
		{
			if (data.Selected)
			{
				return true;
			}
			if (CheckIfStillCanSelectBuff())
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckIfStillCanSelectBuff()
	{
		if (FirstRefresh)
		{
			return true;
		}
		if (IsBuffMaxCountOne || CurrentTeamInfo.LevelInfo.GetMaxBuffCount() > GetCurrentSelectCount())
		{
			return true;
		}
		ScrollingTipsController.Instance.ShowTipsById("BossRushMaxBuffText");
		return false;
	}

	private int GetCurrentSelectCount()
	{
		int num = 0;
		foreach (BuffScrollItemData currentSelectableBuffDatum in CurrentSelectableBuffData)
		{
			if (currentSelectableBuffDatum.Selected)
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshScrollView(bool needGridAnimation = false)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (LoopScrollView != null)
		{
			List<BuffGridItemData> list = new List<BuffGridItemData>();
			FirstRefresh = true;
			int count = CurrentSelectableBuffData.Count;
			for (int i = 0; i < count; i++)
			{
				BuffGridItemData buffGridItemData = new BuffGridItemData();
				buffGridItemData.BuffScrollItemData1 = CurrentSelectableBuffData[i];
				list.Add(buffGridItemData);
			}
			LoopScrollView.RefreshByData(list, keepContentPosition: false, () =>
			{
				FirstRefresh = false;
			}, needGridAnimation);
			((ULGUIBehaviour)GetLoopScrollViewComponent(0)).RootUIComp.Get().SetUIActive(list.Count > 0);
		}
	}

	protected override void OnBeforeHide()
	{
		LoopScrollView?.ClearGridProxies();
	}

	private void RefreshCountText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "BossRushSelectBuffText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			GetCurrentSelectCount().ToString(),
			CurrentTeamInfo.LevelInfo.GetMaxBuffCount().ToString()
		}));
	}
}
