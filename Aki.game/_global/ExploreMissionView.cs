using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreMissionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		MissionLoopScrollView,
		MissionItem,
		CountText
	}

	private int AreaId;

	private readonly List<ExploreAreaMissionData> ExploreAreaMissionDataList = new List<ExploreAreaMissionData>();

	private LoopScrollView<ExploreMissionItem, ExploreAreaMissionData>? MissionLoopScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		if (OpenParam is int areaId)
		{
			AreaId = areaId;
		}
		IReadOnlyList<AreaTaskExplore> areaMissionConfigByAreaId = ExploreProgressConfig.Instance.GetAreaMissionConfigByAreaId(AreaId);
		if (areaMissionConfigByAreaId == null)
		{
			return;
		}
		foreach (AreaTaskExplore item3 in areaMissionConfigByAreaId)
		{
			ExploreAreaMissionData item = new ExploreAreaMissionData(item3);
			ExploreAreaMissionDataList.Add(item);
		}
		ExploreAreaMissionDataList.Sort((ExploreAreaMissionData a, ExploreAreaMissionData b) =>
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Invalid comparison between Unknown and I4
			bool flag = a.IsQuestVisible();
			bool flag2 = b.IsQuestVisible();
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			Nullable questStatus = a.QuestStatus;
			Nullable questStatus2 = b.QuestStatus;
			if (questStatus != questStatus2)
			{
				if ((int)questStatus.GetValueOrDefault() != 3)
				{
					return -1;
				}
				return 1;
			}
			bool flag3 = a.IsBranchQuest();
			bool flag4 = b.IsBranchQuest();
			return (flag3 != flag4) ? (flag3 ? 1 : (-1)) : a.QuestId.CompareTo(b.QuestId);
		});
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		UUIItem? item2 = GetItem(1);
		AActor obj = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		MissionLoopScrollView = new LoopScrollView<ExploreMissionItem, ExploreAreaMissionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null), OnGridProxyCreate);
		MissionLoopScrollView.RefreshByData(ExploreAreaMissionDataList);
		int num = 0;
		foreach (ExploreAreaMissionData exploreAreaMissionData in ExploreAreaMissionDataList)
		{
			if ((int)exploreAreaMissionData.QuestStatus.GetValueOrDefault() == 3)
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "ExploreMissionProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, ExploreAreaMissionDataList.Count }));
	}

	protected override void OnBeforeDestroy()
	{
		AreaId = 0;
		ExploreAreaMissionDataList.Clear();
	}

	private ExploreMissionItem OnGridProxyCreate()
	{
		return new ExploreMissionItem();
	}
}
