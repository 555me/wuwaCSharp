using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryLimitTaskScoreItem : GridProxyAbstract<HonamiStoryScoreRewardData>
{
	private enum EComponent
	{
		RewardItem,
		SpriteBg,
		PnlCanGet,
		TxtPointNum
	}

	private HonamiStoryScoreRewardData Data;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	public Action? OnClickToGet;

	private LevelSequencePlayer? RewardItemLevelSequence;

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
		RewardItemGrid = new SmallItemGrid();
		RewardItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		RewardItemGrid.BindOnExtendToggleClicked(OnClickedGrid);
		RewardItemLevelSequence = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		RewardItemLevelSequence?.Clear();
		RewardItemLevelSequence = null;
	}

	public override void Refresh(HonamiStoryScoreRewardData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetText(3).SetText(data.Score.ToString(), true);
		if (HonamiStoryDefine.Instance.collectStateToScoreRewardMap.TryGetValue(data.State, out string value))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(Data.DropId);
		bool flag = data.State == EHonamiStoryCollectState.Finished;
		GetItem(2).SetUIActive(flag);
		if (flag)
		{
			RewardItemLevelSequence?.PlayLevelSequenceByName("Loop");
		}
		RewardItem = dropPackagePreviewItemList[0];
		RefreshGrid();
	}

	private void RefreshGrid()
	{
		bool lockBlackVisible = Data.State == EHonamiStoryCollectState.Unfinished;
		bool value = Data.State == EHonamiStoryCollectState.Finished;
		bool value2 = Data.State == EHonamiStoryCollectState.GotReward;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = Data,
			ItemConfigId = RewardItem.Value.ItemData.ItemId,
			BottomText = RewardItem.Value.Count.ToString(),
			IsReceivableVisible = value,
			IsReceivedVisible = value2,
			IsRedDotVisible = value
		};
		RewardItemGrid.Apply(parameters);
		RewardItemGrid.SetLockBlackVisible(lockBlackVisible);
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		if (Data.State == EHonamiStoryCollectState.Finished)
		{
			OnClickToGet?.Invoke();
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}
}
