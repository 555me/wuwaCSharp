using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoAbyssRewardItem : GridProxyAbstract<IActivityRewardData>
{
	private class EComponent
	{
		public const int BgSprite = 0;

		public const int ReDotItem = 1;

		public const int Button = 2;

		public const int DoingItem = 3;

		public const int ClaimedItem = 4;

		public const int NameText = 5;

		public const int ProgressText = 6;

		public const int RewardLayout = 7;

		public const int RewardItem = 8;

		public const int MaskItem = 9;
	}

	private IActivityRewardData? RewardData;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(7), InitGridItem);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickButton()
	{
		RewardData?.ClickFunction?.Invoke();
	}

	public override void Refresh(IActivityRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		RewardData = data;
		if (data.NameTextArgs != null)
		{
			GetText(6).SetText(data.NameTextArgs[0] + "/" + data.NameTextArgs[1], true);
			GetText(5).SetText(data.NameText ?? "", true);
		}
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(data.RewardState == EActivityRewardState.Enable);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.RewardState == EActivityRewardState.Disabled);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(data.RewardState == EActivityRewardState.Claimed);
		}
		UUIItem? item3 = GetItem(1);
		if (item3 != null)
		{
			item3.SetUIActive(data.RewardButtonRedDot == true);
		}
		ItemLayout?.RefreshByData(data.RewardList);
		string resourceId = ((data.RewardState != EActivityRewardState.Claimed) ? "SP_ItemBgNor" : "SP_ItemBgFinish");
		UiResource value = UiResourceConfig.Instance.GetResourceConfig(resourceId).Value;
		string path = value.Path;
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(data.RewardState == EActivityRewardState.Claimed);
		}
	}
}
