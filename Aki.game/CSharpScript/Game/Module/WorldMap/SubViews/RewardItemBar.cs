using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class RewardItemBar : UiPanelBase
{
	public static class ERewardItemBarChildCom
	{
		public const int UiTextInstanceTitle = 0;

		public const int UiItemContainer = 1;

		public const int UiItemItem = 2;
	}

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private bool FinishReward;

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
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetGridLayout(1), CreatePropItem);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(ConfigMultiTextLang.GetLocalTextNew("PassReward", (string)null) ?? "", true);
		}
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem data) => FinishReward
		};
	}

	public void RebuildRewardsByData(List<TItem>? data = null)
	{
		RewardLayout?.RefreshByData(data ?? new List<TItem>());
	}

	public void RebuildRewardsByLevelRewardData(CommonLevelPlayPanelRewardData data)
	{
		FinishReward = data.FinishRecord;
		RewardLayout?.RefreshByData(data.ItemList);
	}

	public void SetTitleNewTxt(string newTxtId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), newTxtId);
	}
}
