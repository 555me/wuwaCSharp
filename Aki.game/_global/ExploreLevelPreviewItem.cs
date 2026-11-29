using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ExploreLevelPreviewItem : GridProxyAbstract<CountryExploreLevelRewardData>
{
	private enum EChildType
	{
		ExploreLevelTexture,
		DoneSprite,
		NotDoneText,
		ExploreLevelNameText,
		RewardScrollViewWithScrollBar,
		SpecialSprite,
		TipsText
	}

	private GenericScrollView<CommonItemSmallItemGrid>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollView<CommonItemSmallItemGrid>(GetScrollViewWithScrollbar(4), OnCreateRewardItemGrid);
	}

	protected override void OnBeforeDestroy()
	{
		RewardScrollView = null;
	}

	public override void Refresh(CountryExploreLevelRewardData data, bool isSelected, int gridIndex)
	{
		Dictionary<int, int> dropItemNumMap = data.GetDropItemNumMap();
		List<(int, int)> list = new List<(int, int)>();
		if (dropItemNumMap != null)
		{
			foreach (KeyValuePair<int, int> item in dropItemNumMap)
			{
				list.Add((item.Key, item.Value));
			}
		}
		RewardScrollView?.RefreshByData(list);
		SetTextureByPath(data.GetScoreTexturePath(), GetTexture(0));
		bool flag = ExploreLevelModel.Instance.GetCurrentCountryExploreLevelData()?.GetExploreLevel() >= data.GetExploreLevel();
		((UUIItem)GetSprite(1)).SetUIActive(flag);
		((UUIItem)GetText(2)).SetUIActive(!flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.GetScoreNameId());
		string rewardNameId = data.GetRewardNameId();
		UUIText text = GetText(6);
		if (!string.IsNullOrEmpty(rewardNameId))
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(rewardNameId, (string)null);
			LguiUtil.Instance.SetLocalTextNew(text, "ExploreUnlockPreviewText", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		((UUIItem)GetSprite(5)).SetUIActive(data.IsShowUnlockSprite());
	}

	private ILayoutItem<CommonItemSmallItemGrid> OnCreateRewardItemGrid(object rawData, UUIItem uiItem, int index)
	{
		(int, int) tuple = ((int, int))rawData;
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.RefreshByConfigId(tuple.Item1, tuple.Item2);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}
}
