using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerRewardItem : GridProxyAbstract<TowerReward>
{
	private enum EChildType
	{
		ScrollView,
		TitleText,
		RewardButton,
		ReceivedItem,
		NotReachedItem,
		NotReceivedItem
	}

	private bool RewardReceived;

	private int RewardIndex;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRewardButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(0), InitRewardItem);
	}

	protected override void OnBeforeDestroy()
	{
		RewardScrollView = null;
	}

	public override void Refresh(TowerReward data, bool isSelected, int gridIndex)
	{
		RewardReceived = data.IsReceived == true;
		RewardIndex = data.Index;
		List<TItem> challengeRewards = GetChallengeRewards(data.RewardId);
		RewardScrollView.RefreshByData(challengeRewards, () =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in RewardScrollView.GetScrollItemList())
			{
				scrollItem.SetReceivedVisible(RewardReceived);
			}
		});
		int difficultyMaxStars = TowerModel.Instance.GetDifficultyMaxStars(TowerModel.Instance.CurrentSelectDifficulties);
		GetText(1).SetText(data.Target.ToString(), true);
		GetItem(3).SetUIActive(RewardReceived);
		GetItem(4).SetUIActive(difficultyMaxStars < data.Target);
		GetItem(5).SetUIActive(difficultyMaxStars >= data.Target && !RewardReceived);
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private List<TItem> GetChallengeRewards(int dropId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in (Dictionary<int, int>)obj)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		return list;
	}

	private void OnClickRewardButton()
	{
		int currentSelectDifficulties = TowerModel.Instance.CurrentSelectDifficulties;
		int getReachedStars = TowerModel.Instance.GetDifficultyMaxStars(currentSelectDifficulties);
		List<int> rewardIndexList = (TowerModel.Instance.GetDifficultyReward(currentSelectDifficulties)?.FindAll((TowerReward item) => item.IsReceived == false && getReachedStars >= item.Target))?.ConvertAll((TowerReward item) => item.Index) ?? new List<int>();
		TowerController.Instance.TowerRewardRequest(currentSelectDifficulties, RewardIndex, rewardIndexList);
		GetItem(3).SetUIActive(true);
		GetItem(5).SetUIActive(false);
	}
}
