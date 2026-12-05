using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class MediumItemListPanel : UiPanelBase
{
	public static class ERewardItemBarChildCom
	{
		public const int UiTextInstanceTitle = 0;

		public const int UiItemContainer = 1;

		public const int UiItemItem = 2;
	}

	private GenericLayout<MediumItemListItem, TItem>? RewardLayout;

	public Func<int, string>? GetBottomTextCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<MediumItemListItem, TItem>((UUILayoutBase)(object)GetGridLayout(1), CreateGridItem);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText("", true);
		}
	}

	private MediumItemListItem CreateGridItem()
	{
		return new MediumItemListItem
		{
			GetBottomTextCallback = GetBottomTextCallback
		};
	}

	public void Refresh(List<TItem> data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		GenericLayout<MediumItemListItem, TItem>? rewardLayout = RewardLayout;
		if (rewardLayout != null)
		{
			UniTaskExtensions.Forget(rewardLayout.RefreshByDataAsync(data));
		}
	}

	public void SetTitleNewTxt(string newTxtId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), newTxtId);
	}
}
