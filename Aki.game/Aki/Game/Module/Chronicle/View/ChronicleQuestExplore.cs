using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestExplore : UiPanelBase
{
	private enum EChildType
	{
		ScrollView,
		QuestItem
	}

	private LoopScrollView<ChronicleQuestExploreItem, WanderingTrailsBGroup>? QuestScroll;

	private readonly Dictionary<int, EChronicleQuestState> QuestStates = new Dictionary<int, EChronicleQuestState>();

	private int RecentGroupId;

	public ChronicleQuestTabData? Data { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		QuestScroll = new LoopScrollView<ChronicleQuestExploreItem, WanderingTrailsBGroup>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new ChronicleQuestExploreItem());
	}

	public void Refresh(ChronicleQuestTabData? data)
	{
		if (Data == data)
		{
			RefreshStates();
			return;
		}
		Data = data;
		QuestStates.Clear();
		UpdateQuestStates();
		RefreshList(playGridAnim: true);
	}

	public void RefreshStates()
	{
		if (Data == null || QuestScroll == null)
		{
			return;
		}
		if (UpdateQuestStates())
		{
			RefreshList();
			return;
		}
		int displayGridStartIndex = QuestScroll.GetDisplayGridStartIndex();
		for (int i = 0; i < QuestScroll.GetDisplayGridNum(); i++)
		{
			QuestScroll.UnsafeGetGridProxy(displayGridStartIndex + i)?.RefreshState(RecentGroupId);
		}
	}

	private bool UpdateQuestStates()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (Data == null)
		{
			return flag;
		}
		int recentBranchGroupId = ChronicleModel.Instance.GetRecentBranchGroupId(Data.ZoneId);
		flag |= RecentGroupId != recentBranchGroupId;
		RecentGroupId = recentBranchGroupId;
		foreach (WanderingTrailsBGroup branchGroup in Data.BranchGroups)
		{
			WanderingTrailsBGroup current = branchGroup;
			EChronicleQuestState branchGroupState = ChronicleModel.Instance.GetBranchGroupState(current);
			flag |= !QuestStates.TryGetValue(current.Id, out var value) || value != branchGroupState;
			QuestStates[current.Id] = branchGroupState;
		}
		return flag;
	}

	private void RefreshList(bool playGridAnim = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WanderingTrailsBGroup> readOnlyList2;
		if (Data == null)
		{
			IReadOnlyList<WanderingTrailsBGroup> readOnlyList = Array.Empty<WanderingTrailsBGroup>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			ChronicleModel instance = ChronicleModel.Instance;
			int zoneId = Data.ZoneId;
			WanderingTrailsContent contentConfig = Data.ContentConfig;
			readOnlyList2 = instance.GetBranchGroupsInListOrder(zoneId, contentConfig.Id);
		}
		IReadOnlyList<WanderingTrailsBGroup> readOnlyList3 = readOnlyList2;
		LoopScrollView<ChronicleQuestExploreItem, WanderingTrailsBGroup> questScroll = QuestScroll;
		if (playGridAnim && readOnlyList3.Count > 0 && questScroll.GetDisplayGridNum() > 0)
		{
			((UUIScrollViewComponent)GetLoopScrollViewComponent(0)).StopMovement();
			questScroll.ScrollToGridIndex(0, playGridAnim: false);
		}
		questScroll.RefreshByData(readOnlyList3, !playGridAnim, null, playGridAnim);
	}
}
