using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestLockPreview : UiViewBase
{
	private class EChildComponent
	{
		public const int SubTitleText = 0;

		public const int Content = 1;

		public const int LockReasonItem = 2;
	}

	private List<IOccupationInfo>? OccupationInfo;

	private List<LockReasonItem>? LockReasonItems;

	public QuestLockPreview(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		OccupationInfo = OpenParam as List<IOccupationInfo>;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitLockReasonItems();
	}

	private void InitLockReasonItems()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (OccupationInfo == null || OccupationInfo.Count == 0)
		{
			return;
		}
		LockReasonItems = new List<LockReasonItem>();
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(1);
		foreach (IOccupationInfo item3 in OccupationInfo)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
			LockReasonItem lockReasonItem = new LockReasonItem(item3);
			lockReasonItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
			LockReasonItems.Add(lockReasonItem);
		}
		item.SetUIActive(false);
	}
}
