using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingRewardItem : GridProxyAbstract<ActivityRewardData>
{
	private enum EReward
	{
		NameText,
		NumText,
		RewardLayout,
		RewardItem,
		Button,
		DoingItem,
		ClaimedItem
	}

	private ActivityRewardData? RewardData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitGridItem);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(ActivityRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		RewardData = data;
		GetText(1).SetText(data.NameTextArgs[0] + "/" + data.NameTextArgs[1], true);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "BossPilingActivity_Reward08", new _003C_003Ez__ReadOnlySingleElementList<object>(data.NameTextArgs[1]));
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(data.RewardState == EActivityRewardState.Enable);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.RewardState == EActivityRewardState.Disabled);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(data.RewardState == EActivityRewardState.Claimed);
		}
		ItemLayout?.RefreshByData(data.RewardList ?? Array.Empty<TItem>());
	}

	private void OnClickButton()
	{
		RewardData?.ClickFunction?.Invoke();
	}
}
