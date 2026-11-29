using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerBattleTopPanel : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1
	}

	private class EComponents
	{
		public const int StarButton = 0;

		public const int StarNumText = 1;
	}

	private int StarNum;

	private bool HasAddEventListener;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnStarButtonClick));
		BtnBindInfo = list2;
	}

	public override void Initialize(object param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
	}

	public override void Reset()
	{
		base.Reset();
	}

	private void AddEventListeners()
	{
		if (!HasAddEventListener)
		{
			EventSystem.Instance.Add(EEventName.OnBabelActivityInstInfoUpdate, (Action)OnBabelTowerBattleTopPanelUpdate);
			HasAddEventListener = true;
		}
	}

	private void RemoveEventListeners()
	{
		if (HasAddEventListener)
		{
			EventSystem.Instance.Remove(EEventName.OnBabelActivityInstInfoUpdate, (Action)OnBabelTowerBattleTopPanelUpdate);
			HasAddEventListener = false;
		}
	}

	private void OnStarButtonClick()
	{
		List<IBabelTowerBuffItemData> list = new List<IBabelTowerBuffItemData>();
		List<IBabelTowerBuffItemData> list2 = new List<IBabelTowerBuffItemData>();
		BabelTowerInstanceData currentChallengeInstData = BabelTowerModel.Instance.CurrentChallengeInstData;
		List<int> list3 = currentChallengeInstData?.BuffSelection;
		if (list3 != null)
		{
			foreach (int item3 in list3)
			{
				BabelTowerBuffItemData item = new BabelTowerBuffItemData
				{
					Id = item3,
					IsDeTerm = false,
					CanClick = true,
					ShowStar = false
				};
				list.Add(item);
			}
		}
		List<int> list4 = currentChallengeInstData?.DeTermIdList;
		if (list4 != null)
		{
			foreach (int item4 in list4)
			{
				BabelTowerBuffItemData item2 = new BabelTowerBuffItemData
				{
					Id = item4,
					IsDeTerm = true,
					CanClick = true,
					ShowStar = true
				};
				list2.Add(item2);
			}
		}
		BabelTowerBuffViewData param = new BabelTowerBuffViewData
		{
			BuffDataList = list,
			DeTermDataList = list2
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerBuffView, param);
	}

	private void OnBabelTowerBattleTopPanelUpdate()
	{
		int curStarNum = BabelTowerModel.Instance.GetCurStarNum();
		Update(curStarNum);
	}

	public void Update(int starNum)
	{
		StarNum = starNum;
		Refresh();
	}

	public void Refresh()
	{
		GetText(1).SetText(StarNum.ToString(), true);
	}

	public void StartShow()
	{
		int starNum = BabelTowerModel.Instance.CurrentChallengeInstData?.CurStarNum ?? 0;
		Update(starNum);
		SetVisible(1, bVisible: true);
	}

	public void EndShow()
	{
		SetVisible(1, bVisible: false);
	}

	protected override void OnShowBattleChildView()
	{
		AddEventListeners();
	}

	protected override void OnHideBattleChildView()
	{
		RemoveEventListeners();
	}
}
