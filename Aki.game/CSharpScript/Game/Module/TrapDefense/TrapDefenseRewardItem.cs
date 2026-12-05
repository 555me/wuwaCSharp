using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardItem : GridProxyAbstract<TrapDefenseRewardItemData>
{
	private class EComponentDefine
	{
		public const int BtnWhite = 0;

		public const int TextState = 1;

		public const int SpriteFinished = 2;

		public const int ItemFinished = 3;

		public const int TextDesc = 4;

		public const int ScrollView = 5;

		public const int ItemRedDot = 6;

		public const int BtnBlack = 7;

		public const int TextProgress = 8;
	}

	private TrapDefenseRewardItemData Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> ItemListScrollView;

	public Action<TrapDefenseRewardItemData> OnClaimRewardCallback;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClaimClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemListScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(5), () => new CommonItemSmallItemGrid());
	}

	public override void Refresh(TrapDefenseRewardItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (Data != null)
		{
			((ULGUIBehaviour)GetButton(0)).GetRootComponent().SetUIActive(false);
			((ULGUIBehaviour)GetButton(7)).GetRootComponent().SetUIActive(data.State == ETrapDefenseRewardState.CanClaim);
			((UUIItem)GetText(1)).SetUIActive(data.State != ETrapDefenseRewardState.CanClaim && data.State != ETrapDefenseRewardState.Claimed);
			if (data.State == ETrapDefenseRewardState.Lock)
			{
				GetText(1).SetText(data.GetUnlockRemainTimeStr(), true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), data.Desc);
			GetItem(6).SetUIActive(false);
			GetItem(3).SetUIActive(data.State == ETrapDefenseRewardState.Claimed);
			((UUIItem)GetSprite(2)).SetUIActive(data.State == ETrapDefenseRewardState.Claimed);
			GetText(8).SetText($"{data.CurProgress}/{data.Target}", true);
			ItemListScrollView.RefreshByData(data.ItemList);
		}
	}

	private void OnClaimClick()
	{
		OnClaimRewardCallback?.Invoke(Data);
	}
}
