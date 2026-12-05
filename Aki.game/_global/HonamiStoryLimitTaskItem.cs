using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryLimitTaskItem : GridProxyAbstract<HonamiStoryLimitTaskData>
{
	private HonamiStoryLimitTaskData? Data;

	public Action<int> OnClickToGet = (int _) =>
	{
	};

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnJumpBtnClick));
		num++;
		span2[num] = (1, new Action(OnGetBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(HonamiStoryLimitTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(Data.DropId);
		RewardScroll.RefreshByData(dropPackagePreviewItemList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		bool uIActive = data.Status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive2 = data.Status == EActivityTaskState.FinishedAndUnclaimed;
		bool flag = data.Status == EActivityTaskState.Active;
		GetItem(7).SetUIActive(uIActive2);
		GetItem(3).SetUIActive(uIActive);
		((UUIItem)GetText(2)).SetUIActive(flag && data.JumpId == 0);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive2);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag && data.JumpId > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TaskName, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
	}

	private void OnJumpBtnClick()
	{
		SkipTaskManager.RunByConfigId(Data.JumpId);
	}

	private void OnGetBtnClick()
	{
		OnClickToGet?.Invoke(Data.Id);
	}
}
