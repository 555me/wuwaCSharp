using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MowingTowerBuffView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int LoopScrollView = 1;

		public const int SelectCountText = 2;

		public const int ConfirmButton = 3;

		public const int LoopItem = 4;
	}

	private PopupCaptionItem? CaptionItem;

	private MowingTowerTeamInfo? CurrentTeamInfo;

	private List<BuffScrollItemData>? CurrentSelectableBuffData;

	private bool FirstRefresh = true;

	private LoopScrollView<BuffGridItem, BuffGridItemData>? LoopScrollView;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsBuffMaxCountOne = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickConfirmButton)) };
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetTitleByTextIdAndArgNew("MowingTowerBuffViewTitle");
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		LoopScrollView = new LoopScrollView<BuffGridItem, BuffGridItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private BuffGridItem CreateLoopItem()
	{
		return new BuffGridItem();
	}

	private void OnClickConfirmButton()
	{
		List<MowingTowerBuffInfo> list = new List<MowingTowerBuffInfo>();
		int num = 1;
		for (int i = 0; i < CurrentSelectableBuffData.Count; i++)
		{
			BuffScrollItemData buffScrollItemData = CurrentSelectableBuffData[i];
			if (buffScrollItemData.Selected)
			{
				MowingTowerBuffInfo mowingTowerBuffInfo = new MowingTowerBuffInfo();
				mowingTowerBuffInfo.BuffId = buffScrollItemData.BuffId;
				mowingTowerBuffInfo.ChangeAble = true;
				mowingTowerBuffInfo.Slot = num;
				num++;
				list.Add(mowingTowerBuffInfo);
			}
		}
		int currentSelectCount = GetCurrentSelectCount();
		if (currentSelectCount < CurrentTeamInfo.GetBuffMaxCount())
		{
			for (int j = currentSelectCount; j < CurrentTeamInfo.GetBuffMaxCount(); j++)
			{
				MowingTowerBuffInfo indexPrepareSelectBuff = CurrentTeamInfo.GetIndexPrepareSelectBuff(j);
				MowingTowerBuffInfo mowingTowerBuffInfo2 = new MowingTowerBuffInfo();
				mowingTowerBuffInfo2.BuffId = 0;
				mowingTowerBuffInfo2.ChangeAble = indexPrepareSelectBuff?.ChangeAble ?? true;
				mowingTowerBuffInfo2.Slot = num;
				num++;
				list.Add(mowingTowerBuffInfo2);
			}
		}
		CurrentTeamInfo.SetPrepareSelectBuff(list.ToArray());
		EventSystem.Instance.Emit(EEventName.ChangeMowingTowerBuff);
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		TryShowAnimation();
		CurrentTeamInfo = MowingTowerModel.Instance.CurrentTeamInfo;
		CurrentSelectableBuffData = new List<BuffScrollItemData>();
		List<MowingTowerBuffInfo> optionBuff = CurrentTeamInfo.GetOptionBuff();
		List<MowingTowerBuffInfo> prepareSelectBuff = CurrentTeamInfo.GetPrepareSelectBuff();
		for (int i = 0; i < optionBuff.Count; i++)
		{
			MowingTowerBuffInfo mowingTowerBuffInfo = optionBuff[i];
			BuffScrollItemData buffScrollItemData = new BuffScrollItemData();
			buffScrollItemData.BuffId = mowingTowerBuffInfo.BuffId;
			bool selected = false;
			for (int j = 0; j < prepareSelectBuff.Count; j++)
			{
				if (prepareSelectBuff[j].BuffId == mowingTowerBuffInfo.BuffId)
				{
					selected = true;
					break;
				}
			}
			buffScrollItemData.Selected = selected;
			buffScrollItemData.SelectedAtStart = buffScrollItemData.Selected;
			buffScrollItemData.OnClickToggle = OnClickToggle;
			buffScrollItemData.CheckClickAble = CheckClickAble;
			CurrentSelectableBuffData.Add(buffScrollItemData);
		}
		RefreshScrollView();
		RefreshCountText();
		IsBuffMaxCountOne = CurrentTeamInfo.LevelInfo.GetMaxBuffCount() == 1;
	}

	private void TryShowAnimation()
	{
		string sequenceName = "Start";
		if (MowingTowerModel.Instance.PlayBackAnimation)
		{
			sequenceName = "ShowView";
		}
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
		MowingTowerModel.Instance.PlayBackAnimation = false;
	}

	private void OnClickToggle(BuffScrollItemData data)
	{
		if (IsBuffMaxCountOne && !data.Selected)
		{
			for (int i = 0; i < CurrentSelectableBuffData.Count; i++)
			{
				CurrentSelectableBuffData[i].Selected = false;
			}
		}
		data.Selected = !data.Selected;
		RefreshScrollView();
		RefreshCountText();
	}

	private bool CheckClickAble(BuffScrollItemData data)
	{
		if (FirstRefresh)
		{
			return true;
		}
		if (data.Selected)
		{
			return true;
		}
		if (CheckIfStillCanSelectBuff())
		{
			return true;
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
		for (int i = 0; i < CurrentSelectableBuffData.Count; i++)
		{
			if (CurrentSelectableBuffData[i].Selected)
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshScrollView()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (LoopScrollView == null)
		{
			return;
		}
		List<BuffGridItemData> list = new List<BuffGridItemData>();
		FirstRefresh = true;
		for (int i = 0; i < CurrentSelectableBuffData.Count; i += 2)
		{
			BuffGridItemData buffGridItemData = new BuffGridItemData();
			buffGridItemData.BuffScrollItemData1 = CurrentSelectableBuffData[i];
			if (i + 1 >= CurrentSelectableBuffData.Count)
			{
				list.Add(buffGridItemData);
				break;
			}
			buffGridItemData.BuffScrollItemData2 = CurrentSelectableBuffData[i + 1];
			list.Add(buffGridItemData);
		}
		LoopScrollView.RefreshByData(list, keepContentPosition: false, () =>
		{
			FirstRefresh = false;
		});
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(list.Count > 0);
	}

	protected override void OnBeforeHide()
	{
		LoopScrollView?.ClearGridProxies();
	}

	private void RefreshCountText()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
