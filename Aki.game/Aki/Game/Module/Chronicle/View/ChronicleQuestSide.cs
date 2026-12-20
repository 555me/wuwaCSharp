using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestSide : UiPanelBase
{
	private enum EChildType
	{
		ScrollView,
		Viewport,
		Content,
		AreaTitle,
		QuestItem
	}

	private MultiTemplateScrollView? QuestScroll;

	private readonly HashSet<int> CollapsedAreaIds = new HashSet<int>();

	private readonly Dictionary<int, EChronicleQuestState> QuestStates = new Dictionary<int, EChronicleQuestState>();

	public ChronicleQuestTabData? Data { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		QuestScroll = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
	}

	public void Refresh(ChronicleQuestTabData? data)
	{
		if (Data == data)
		{
			RefreshStates();
			return;
		}
		Data = data;
		CollapsedAreaIds.Clear();
		QuestStates.Clear();
		UpdateQuestStates();
		RefreshList(resetPosition: true);
	}

	public void ResetExpanded()
	{
		if (CollapsedAreaIds.Count != 0)
		{
			CollapsedAreaIds.Clear();
			UpdateQuestStates();
			RefreshList();
		}
	}

	public void RefreshStates()
	{
		if (UpdateQuestStates())
		{
			RefreshList();
		}
	}

	private bool UpdateQuestStates()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (Data == null)
		{
			return flag;
		}
		foreach (WanderingTrailsBGroup branchGroup in Data.BranchGroups)
		{
			WanderingTrailsBGroup current = branchGroup;
			EChronicleQuestState branchGroupState = ChronicleModel.Instance.GetBranchGroupState(current);
			flag |= !QuestStates.TryGetValue(current.Id, out var value) || value != branchGroupState;
			QuestStates[current.Id] = branchGroupState;
		}
		return flag;
	}

	private void RefreshList(bool resetPosition = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		if (Data != null)
		{
			ChronicleModel instance = ChronicleModel.Instance;
			int zoneId = Data.ZoneId;
			WanderingTrailsContent contentConfig = Data.ContentConfig;
			foreach (Group<int, WanderingTrailsBGroup> item in NoLinq.GroupBy<WanderingTrailsBGroup, int>((IEnumerable<WanderingTrailsBGroup>)instance.GetBranchGroupsInListOrder(zoneId, contentConfig.Id), (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.AreaId)))
			{
				bool flag = !CollapsedAreaIds.Contains(item.Key);
				int finishedCount = NoLinq.Count<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)item, (Func<WanderingTrailsBGroup, bool>)((WanderingTrailsBGroup group) => QuestStates[group.Id] == EChronicleQuestState.Finished));
				list.Add(new ChronicleQuestAreaGridData
				{
					Data = new ChronicleQuestAreaData(item.Key, finishedCount, item.Count, flag, OnAreaExpandedChanged)
				});
				if (!flag)
				{
					continue;
				}
				Enumerator<int, WanderingTrailsBGroup> enumerator2 = item.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						WanderingTrailsBGroup current2 = enumerator2.Current;
						list.Add(new ChronicleQuestSideGridData
						{
							Data = current2
						});
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		QuestScroll.RefreshByData(new MultiTemplateScrollViewRefreshContext(list)
		{
			KeepContentPosition = !resetPosition,
			ScrollToGridIndex = ((!resetPosition) ? (-1) : 0),
			PlayGridAnim = true
		});
	}

	private void OnAreaExpandedChanged(int areaId, bool expanded)
	{
		if (expanded)
		{
			CollapsedAreaIds.Remove(areaId);
		}
		else
		{
			CollapsedAreaIds.Add(areaId);
		}
		RefreshList();
	}
}
