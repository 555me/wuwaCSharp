using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeAvailableListView : UiViewBase
{
	private class EComponentDefine
	{
		public const int LoopScrollView = 0;

		public const int ItemQuest = 1;

		public const int TextNum = 2;
	}

	private LoopScrollView<QuestTreeAvailableNodeItem, QuestTreeNodeData> LoopScrollView;

	public QuestTreeAvailableListView(UiViewInfo info)
		: base(info)
	{
	}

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
		List<QuestTreeNodeData> data = (OpenParam as List<QuestTreeNodeData>) ?? new List<QuestTreeNodeData>();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		LoopScrollView = new LoopScrollView<QuestTreeAvailableNodeItem, QuestTreeNodeData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new QuestTreeAvailableNodeItem());
		LoopScrollView.RefreshByData(data);
	}
}
