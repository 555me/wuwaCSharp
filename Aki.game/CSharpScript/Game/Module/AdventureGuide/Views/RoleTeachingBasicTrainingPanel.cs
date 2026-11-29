using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingBasicTrainingPanel : UiPanelBase
{
	private enum EComponent
	{
		DungeonScroll = 1,
		DungeonItem
	}

	private LoopScrollView<RoleTeachingDungeonItem, RoleTeachingDungeonItemData>? DungeonList;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		DungeonList = new LoopScrollView<RoleTeachingDungeonItem, RoleTeachingDungeonItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new RoleTeachingDungeonItem(), isAsync: true);
	}

	public void Refresh()
	{
		List<SoundAreaDetectionRecord> basicTrainingDungeonRecords = AdventureGuideModel.Instance.GetBasicTrainingDungeonRecords();
		List<RoleTeachingDungeonItemData> list = new List<RoleTeachingDungeonItemData>(basicTrainingDungeonRecords.Count);
		for (int i = 0; i < basicTrainingDungeonRecords.Count; i++)
		{
			list.Add(new RoleTeachingDungeonItemData
			{
				DetectRecordData = basicTrainingDungeonRecords[i]
			});
		}
		DungeonList.RefreshByData(list, keepContentPosition: false, null, playGridAnim: true);
	}

	protected override void OnBeforeDestroy()
	{
		DungeonList?.ClearGridProxies();
		DungeonList = null;
	}
}
