using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RewardListView : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		NoCount = 1,
		SilentArea
	}

	private enum EChildComponent
	{
		TogRewardList,
		PnlTips,
		PnlLayout,
		PnlItem
	}

	private GenericLayout<TreasureChestCountItem, TreasureChestRowData>? ItemLayout;

	private LevelSequencePlayer? SequencePlayer;

	private Nullable PoppedStatType;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClosed);
		AddEvents();
	}

	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CreateItemLayout();
		return UniTask.CompletedTask;
	}

	public override void Reset()
	{
		RemoveEvents();
		SequencePlayer = null;
		ItemLayout?.ClearChildren();
		ItemLayout = null;
		base.Reset();
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleRewardList));
		BtnBindInfo = list2;
	}

	public override void ShowBattleVisibleChildView(bool checkVisible = false)
	{
		CollapseToDefault();
		base.ShowBattleVisibleChildView(checkVisible);
	}

	public void SetSilentAreaHide(bool hide)
	{
		SetVisible(2, !hide);
	}

	public void CollapseToDefault()
	{
		PoppedStatType = null;
		StopSequences();
		CollapseTips();
		RefreshRows();
		UpdateVisible();
	}

	protected override void OnHideBattleChildView()
	{
		CollapseToDefault();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<Nullable>(EEventName.OnTreasureChestCountChanged, OnTreasureChestCountChanged);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
		UUIItem? item = GetItem(1);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((AUIBaseActor)obj2).OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<Nullable>(EEventName.OnTreasureChestCountChanged, OnTreasureChestCountChanged);
		EventSystem.Instance.Remove<int?, int>(EEventName.ChangeArea, OnChangeArea);
		UUIItem? item = GetItem(1);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((FScriptDelegate)((AUIBaseActor)obj2).OnSequencePlayEvent).Unbind();
		}
	}

	private void OnChangeArea(int? preAreaId, int areaId)
	{
		CollapseToDefault();
	}

	private void CreateItemLayout()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(2);
		UUIItem? item = GetItem(3);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			ItemLayout = new GenericLayout<TreasureChestCountItem, TreasureChestRowData>((UUILayoutBase)(object)verticalLayout, () => new TreasureChestCountItem(), val);
		}
	}

	private void RefreshRows(Nullable gainedStatType = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<TreasureChestCountData> curTreasureChestCountList = MapModel.Instance.GetCurTreasureChestCountList();
		List<TreasureChestRowData> list = new List<TreasureChestRowData>(curTreasureChestCountList.Count);
		for (int i = 0; i < curTreasureChestCountList.Count; i++)
		{
			TreasureChestCountData val = curTreasureChestCountList[i];
			list.Add(new TreasureChestRowData(val, i == curTreasureChestCountList.Count - 1, (Nullable)val.StatType == gainedStatType));
		}
		ItemLayout?.RefreshByData(list);
	}

	private void UpdateVisible(bool keepVisible = false)
	{
		List<TreasureChestCountData> curTreasureChestCountList = MapModel.Instance.GetCurTreasureChestCountList();
		bool flag = curTreasureChestCountList.Exists((TreasureChestCountData info) => info.CurrentCount < info.TotalCount);
		SetVisible(1, curTreasureChestCountList.Count > 0 && (keepVisible | flag));
	}

	private void OnTreasureChestCountChanged(Nullable gainedStatType)
	{
		bool flag = gainedStatType.HasValue && IsEnable && BaseVisible;
		UpdateVisible(flag);
		if (!flag)
		{
			RefreshRows();
			return;
		}
		PoppedStatType = gainedStatType;
		PlayShow();
	}

	private void PlayShow()
	{
		StopSequences();
		ExpandTips();
		SequencePlayer?.PlayLevelSequenceByName("Show");
	}

	private void PlayHide()
	{
		StopSequences();
		SequencePlayer?.PlayLevelSequenceByName("Hide");
	}

	private void StopSequences()
	{
		StopSequence("Show");
		StopSequence("Hide");
	}

	private void StopSequence(string sequenceName)
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence(sequenceName))
		{
			SequencePlayer.StopSequenceByKey(sequenceName);
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (!(sequenceName != "Show") && !(eventName != "NumChange"))
		{
			RefreshRows(PoppedStatType);
		}
	}

	private void OnSequenceClosed(string sequenceName)
	{
		if (sequenceName == "Show")
		{
			if (PoppedStatType.HasValue)
			{
				PlayHide();
			}
		}
		else if (!(sequenceName != "Hide"))
		{
			CollapseToDefault();
		}
	}

	private void OnToggleRewardList(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState != 1)
		{
			PlayHide();
			return;
		}
		PoppedStatType = null;
		PlayShow();
	}

	private void ExpandTips()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SetToggleState((EToggleState)1);
	}

	private void CollapseTips()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetToggleState((EToggleState)0);
	}

	private void SetToggleState(EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null && extendToggle.GetToggleState() != state)
		{
			extendToggle.SetToggleStateForce(state, false, false, false);
		}
	}
}
