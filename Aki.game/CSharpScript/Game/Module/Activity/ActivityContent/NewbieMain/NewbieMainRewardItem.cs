using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public class NewbieMainRewardItem : GridProxyAbstract<NewbieMainRewardItemData>
{
	private class EComponents
	{
		public const int BarItem = 0;

		public const int BarSprite = 1;

		public const int RewardGridItem = 2;

		public const int NeedCountText = 3;
	}

	private NewbieMainRewardItemData? RewardData;

	private SmallItemGrid? RewardGrid;

	private Action<NewbieMainRewardItemData>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardGrid = new SmallItemGrid();
		RewardGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnClickGrid();
		});
		RewardGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		RewardGrid.CreateThenShowByActor(((UActorComponent)GetItem(2)).GetOwner());
	}

	public void SetClickCallback(Action<NewbieMainRewardItemData> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(NewbieMainRewardItemData data, bool isSelected, int gridIndex)
	{
		RewardData = data;
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Score.ToString(), true);
		}
		RefreshRewardGrid(data);
		float fillAmount = ((data.State == ENewbieScoreRewardState.UnAchieved) ? 0f : 1f);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private void RefreshRewardGrid(NewbieMainRewardItemData data)
	{
		if (RewardGrid != null && data.PreviewReward.HasValue)
		{
			TItem value = data.PreviewReward.Value;
			bool value2 = data.State == ENewbieScoreRewardState.Claimable;
			bool value3 = data.State == ENewbieScoreRewardState.Claimed;
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = value,
				ItemConfigId = value.ItemData.ItemId,
				BottomText = ((value.Count > 0) ? $"{value.Count}" : ""),
				IsReceivableVisible = value2,
				IsReceivedVisible = value3,
				IsRedDotVisible = value2
			};
			RewardGrid.ApplyPropSmallItemGrid(parameters);
		}
	}

	private void OnClickGrid()
	{
		if (RewardData != null)
		{
			ClickCallback?.Invoke(RewardData);
		}
	}
}
