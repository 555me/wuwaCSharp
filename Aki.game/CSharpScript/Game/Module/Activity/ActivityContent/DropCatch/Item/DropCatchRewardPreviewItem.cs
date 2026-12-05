using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRewardPreviewItem : GridProxyAbstract<IDropCatchRewardPreviewData>
{
	private int CfgId;

	private Action<int> ClickCallback = (int index) =>
	{
	};

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private GenericLayout<DropCatchRewardStarItem, bool>? StarLayout;

	private bool IsRewarded;

	private const int PROGRESS_BAR_NORMAL_HEIGHT = 224;

	private const int PROGRESS_BAR_LAST_HEIGHT = 194;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClicked)) };
	}

	protected override void OnStart()
	{
		if (RewardScrollView == null)
		{
			UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
			if (scrollViewWithScrollbar != null)
			{
				RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreateRewardItem);
			}
			StarLayout = new GenericLayout<DropCatchRewardStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateStarItem);
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsRewarded
		};
	}

	private DropCatchRewardStarItem CreateStarItem()
	{
		return new DropCatchRewardStarItem();
	}

	public override void Refresh(IDropCatchRewardPreviewData data, bool isSelected, int gridIndex)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		CfgId = data.CfgId;
		Nullable dropCatchRewardById = DropCatchConfig.Instance.GetDropCatchRewardById(CfgId);
		if (dropCatchRewardById.HasValue)
		{
			IsRewarded = data.State == EDropCatchLevelState.Rewarded;
			bool flag = data.State == EDropCatchLevelState.Unlock || data.State == EDropCatchLevelState.Rewarded;
			UUIArtText artText = GetArtText(2);
			bool flag2 = flag;
			Nullable val = ((UUIItem)artText).changeColor;
			((UUIItem)artText).SetChangeColor(flag2, ref val);
			UUISprite sprite = GetSprite(0);
			bool flag3 = flag;
			val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag3, ref val);
			UUISprite sprite2 = GetSprite(1);
			bool flag4 = flag;
			val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag4, ref val);
			UUIButtonComponent? button = GetButton(7);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.State == EDropCatchLevelState.Unlock);
			}
			UUISprite? sprite3 = GetSprite(5);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(IsRewarded);
			}
			UUISprite? sprite4 = GetSprite(8);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetUIActive(flag);
			}
			DropCatchReward value;
			if (artText != null)
			{
				value = dropCatchRewardById.Value;
				artText.SetText(value.Score.ToString().PadLeft(5, '0'));
			}
			value = dropCatchRewardById.Value;
			List<TItem> list;
			if (value.DropId <= 0)
			{
				list = new List<TItem>();
			}
			else
			{
				RewardConfig instance = RewardConfig.Instance;
				value = dropCatchRewardById.Value;
				list = instance.GetDropPackagePreviewItemList(value.DropId);
			}
			List<TItem> data2 = list;
			RewardScrollView?.RefreshByData(data2);
			List<bool> list2 = new List<bool>();
			for (int i = 0; i < gridIndex + 1; i++)
			{
				list2.Add(flag);
			}
			StarLayout?.RefreshByData(list2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetHeight((float)(data.IsLast ? 194 : 224));
			}
		}
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	private void OnClicked()
	{
		ClickCallback?.Invoke(CfgId);
	}
}
