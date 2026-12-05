using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRewardItem : GridProxyAbstract<IActivityRewardData>
{
	private class ERewardComponent
	{
		public const int TitleTxt = 0;

		public const int DescTxt = 1;

		public const int RewardLayout = 2;

		public const int RewardItem = 3;

		public const int ReceiveBtn = 4;

		public const int InProgressTxt = 5;

		public const int ReceivedSprite = 6;

		public const int RedDotItem = 7;

		public const int JumpBtn = 8;
	}

	private IActivityRewardData? Data;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	private ButtonItem? ReceiveButton;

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
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickJumpBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(2);
		if (horizontalLayout != null)
		{
			ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)horizontalLayout, InitGridItem);
		}
		UUIButtonComponent button = GetButton(4);
		if (button != null)
		{
			ReceiveButton = new ButtonItem(((ULGUIBehaviour)button).RootUIComp.Get());
			ReceiveButton.SetFunction((int _) =>
			{
				OnClickReceiveBtn();
			});
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(IActivityRewardData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshTitle(data);
		RefreshDesc(data);
		RefreshRewardList(data);
		RefreshState(data);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void RefreshTitle(IActivityRewardData data)
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			if (!string.IsNullOrEmpty(data.NameTextId))
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.NameTextId, data.NameTextArgs ?? Array.Empty<string>());
			}
			else
			{
				text.SetText(data.NameText, true);
			}
		}
	}

	private void RefreshDesc(IActivityRewardData data)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.ProgressText != null);
		}
		if (text != null)
		{
			text.SetText(data.ProgressText ?? "", true);
		}
	}

	private void RefreshRewardList(IActivityRewardData data)
	{
		if (ItemLayout != null)
		{
			TItem[] array = data.RewardList ?? Array.Empty<TItem>();
			ItemLayout.SetActive(array.Length != 0);
			if (array.Length != 0)
			{
				ItemLayout.RefreshByData(array);
			}
		}
	}

	private void RefreshState(IActivityRewardData data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		EActivityRewardState rewardState = data.RewardState;
		UUIButtonComponent? button = GetButton(8);
		UUIItem item = GetItem(6);
		UUIText text = GetText(5);
		bool flag = rewardState == EActivityRewardState.Enable;
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			UUIItem val = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		ReceiveButton?.SetRedDotVisible(flag && data.RewardButtonRedDot == true);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		if (item != null)
		{
			item.SetUIActive(rewardState == EActivityRewardState.Claimed);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(rewardState == EActivityRewardState.Disabled);
		}
		if (rewardState == EActivityRewardState.Disabled && text != null)
		{
			if (data.RewardButtonTextId != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.RewardButtonTextId);
			}
			else if (data.RewardButtonText != null)
			{
				text.SetText(data.RewardButtonText, true);
			}
		}
	}

	private void OnClickReceiveBtn()
	{
		if (Data != null && Data.RewardState == EActivityRewardState.Enable)
		{
			Data.ClickFunction?.Invoke();
		}
	}

	private void OnClickJumpBtn()
	{
		if (Data != null && Data.RewardState == EActivityRewardState.Disabled)
		{
			Data.ClickFunction?.Invoke();
		}
	}
}
