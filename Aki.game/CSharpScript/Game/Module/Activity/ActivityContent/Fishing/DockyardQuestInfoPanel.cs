using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardQuestInfoPanel : UiPanelBase, IDockyardLeftTipsInterface
{
	private class EComponentDefine
	{
		public const int TxtTitle = 0;

		public const int ListLayout = 1;

		public const int ListItem = 2;

		public const int ButtonQuest = 3;

		public const int ButtonExit = 4;
	}

	protected LevelSequencePlayer LevelSequencePlayer;

	protected GenericLayout<QuestInfoItem, IFishingDockQuestChildItemData> ListLayout;

	public Action? ExitFunc;

	public bool LockState { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnQuestClick));
		num++;
		span2[num] = (4, new Action(OnExitClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ListLayout = new GenericLayout<QuestInfoItem, IFishingDockQuestChildItemData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateItem);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string eventName) =>
		{
			if (eventName == "Hide")
			{
				SetActive(visibility: false);
			}
		});
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.FishingRefreshBackpackData, (Action)RefreshList);
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.FishingRefreshBackpackData, (Action)RefreshList);
	}

	private QuestInfoItem CreateItem()
	{
		return new QuestInfoItem();
	}

	public void SetPanelVisible(bool bVisible)
	{
		if (!LockState)
		{
			if (bVisible)
			{
				LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				LevelSequencePlayer.PlaySequencePurely("Show");
				SetActive(visibility: true);
			}
			else
			{
				LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				LevelSequencePlayer.PlaySequencePurely("Hide");
			}
		}
	}

	public void Refresh()
	{
		RefreshList();
	}

	private void RefreshList()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (FishingQuestModel.Instance.CurrentTraceEntrust == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_NotTraceEntrustInShip");
			((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(FishingQuestModel.Instance.CurrentTraceEntrust);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		FishingEntrust value = fishingEntrust.Value;
		Dictionary<int, int> dictionary = value.EntrustTarget();
		List<IFishingDockQuestChildItemData> list = new List<IFishingDockQuestChildItemData>();
		value = fishingEntrust.Value;
		Dictionary<int, string> dictionary2 = value.TargetDesText();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int itemCountByItemId = DockyardModel.Instance.GetItemCountByItemId(item2.Key);
			FishingDockQuestChildItemData item = new FishingDockQuestChildItemData
			{
				MaxCount = item2.Value,
				CurrentCount = itemCountByItemId,
				DesText = (dictionary2.TryGetValue(item2.Key, out var value2) ? value2 : string.Empty)
			};
			list.Add(item);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		value = fishingEntrust.Value;
		instance.SetLocalTextNew(text, value.Name);
		ListLayout.RefreshByData(list);
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(true);
	}

	public void SetButtonQuestVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void SetButtonExitVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(bVisible);
	}

	private void OnQuestClick()
	{
		FishingController.Instance.OpenFishingQuestView();
	}

	private void OnExitClick()
	{
		ExitFunc?.Invoke();
	}
}
