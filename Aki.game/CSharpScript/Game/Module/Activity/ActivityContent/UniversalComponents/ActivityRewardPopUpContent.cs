using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class ActivityRewardPopUpContent : GridProxyAbstract<IActivityRewardData>
{
	private ButtonItem? ButtonItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	public Action? CloseViewFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(1), InitGridItem);
		ButtonItem = new ButtonItem(GetItem(3));
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(IActivityRewardData data, bool isSelected, int gridIndex)
	{
		if (!string.IsNullOrEmpty(data.NameTextId))
		{
			string[] args = data.NameTextArgs ?? Array.Empty<string>();
			RefreshTitleByTextId(data.NameTextId, args);
		}
		else
		{
			RefreshTitle(data.NameText);
		}
		RefreshLayout(data.RewardList ?? Array.Empty<TItem>(), data.RewardState);
		RefreshState(data);
	}

	private void RefreshTitle(string text)
	{
		GetText(0).SetText(text, true);
	}

	private void RefreshTitleByTextId(string textId, string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	private void RefreshLayout(TItem[] itemList, EActivityRewardState dataState)
	{
		ItemLayout?.SetActive(itemList.Length != 0);
		if (itemList.Length != 0)
		{
			ItemLayout?.RefreshByData(itemList);
		}
	}

	private void RefreshState(IActivityRewardData data)
	{
		ButtonItem.SetActive(data.RewardState == EActivityRewardState.Enable);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.RewardState == EActivityRewardState.Claimed);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.RewardState == EActivityRewardState.Disabled);
		}
		switch (data.RewardState)
		{
		case EActivityRewardState.Enable:
			ButtonItem?.SetRedDotVisible(data.RewardButtonRedDot ?? true);
			if (data.ClickFunction != null)
			{
				ButtonItem?.SetFunction((int _) =>
				{
					data.ClickFunction?.Invoke();
					if (data.ClickFunctionAndCloseSelf == true)
					{
						CloseViewFunction?.Invoke();
					}
				});
			}
			if (data.RewardButtonTextId != null)
			{
				ButtonItem?.SetLocalTextNew(data.RewardButtonTextId);
			}
			else if (data.RewardButtonText != null)
			{
				ButtonItem?.SetText(data.RewardButtonText);
			}
			break;
		case EActivityRewardState.Disabled:
			ButtonItem?.SetRedDotVisible(bVisible: false);
			if (data.RewardButtonTextId != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), data.RewardButtonTextId);
			}
			else if (data.RewardButtonText != null)
			{
				GetText(5).SetText(data.RewardButtonText, true);
			}
			break;
		case EActivityRewardState.Claimed:
			break;
		}
	}
}
