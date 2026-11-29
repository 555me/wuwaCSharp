using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeActivityTabInstanceItem : UiPanelBase
{
	private class ERoguelikeActivityTabInstanceItemDefine
	{
		public const int SpriteIcon = 0;

		public const int TxtName = 1;

		public const int RewardContent = 2;

		public const int RewardItem = 3;

		public const int BtnConfirm = 4;
	}

	public int InstanceId;

	public List<CommonItemSmallItemGrid> ItemGridList = new List<CommonItemSmallItemGrid>();

	public bool IsShowReward;

	public List<TItem> RewardItemList = new List<TItem>();

	public RoguelikeActivityTabInstanceItem(int instanceId)
	{
		InstanceId = instanceId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Update(InstanceId);
	}

	protected void Update(int instanceId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		InstanceDungeon value = config.Value;
		instance.SetLocalTextNew(text, value.MapName);
		int? instanceRewardId = InstanceDungeonConfig.Instance.GetInstanceRewardId(instanceId);
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceRewardId.GetValueOrDefault());
		RewardItemList = exchangeRewardPreviewRewardList;
		IsShowReward = RewardItemList != null && RewardItemList.Count > 0;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		UUIItem item = GetItem(2);
		bool receivedVisible = !ExchangeRewardModel.Instance.GetInstanceDungeonIfCanExchange(instanceId);
		for (int i = 0; i < RewardItemList.Count; i++)
		{
			TItem data = RewardItemList[i];
			CommonItemSmallItemGrid commonItemSmallItemGrid = null;
			if (i < ItemGridList.Count)
			{
				commonItemSmallItemGrid = ItemGridList[i];
			}
			if (commonItemSmallItemGrid == null)
			{
				commonItemSmallItemGrid = new CommonItemSmallItemGrid();
				commonItemSmallItemGrid.Initialize(LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)item));
				ItemGridList.Add(commonItemSmallItemGrid);
			}
			commonItemSmallItemGrid.Refresh(data);
			commonItemSmallItemGrid.SetReceivedVisible(receivedVisible);
			commonItemSmallItemGrid.SetActive(visibility: true);
		}
		for (int j = RewardItemList.Count; j < ItemGridList.Count; j++)
		{
			ItemGridList[j].SetActive(visibility: false);
		}
		GetItem(3).SetUIActive(false);
	}
}
