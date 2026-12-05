using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoRewardItem : GridProxyAbstract<KurotatoRewardItemData>
{
	private enum EComponents
	{
		TextName,
		TextProgress,
		Scroll,
		GridItem,
		TextDoing,
		BtnReceive,
		SpriteReceive,
		ItemRedDot,
		PanelDone
	}

	private Action? ReceiveClickCallback;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickReceive));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), () => new CommonItemSmallItemGrid());
	}

	public void SetReceiveClickCallback(Action callback)
	{
		ReceiveClickCallback = callback;
	}

	private void OnClickReceive()
	{
		ReceiveClickCallback?.Invoke();
	}

	public override void Refresh(KurotatoRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.GetTitle());
		GetText(1).SetText($"{data.Current}/{data.Target}", true);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(data.GetDropId());
		RewardScroll?.RefreshByData(dropPackagePreviewItemList);
		RewardScroll?.LateScrollToLeft(0);
		bool uIActive = data.Status == EKurotatoRewardStatus.Doing;
		bool uIActive2 = data.Status == EKurotatoRewardStatus.Taken;
		bool uIActive3 = data.Status == EKurotatoRewardStatus.CanReceive;
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive3);
			}
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive3);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive3);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}
}
