using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeMemoryRewardItem : GridProxyAbstract<RoguelikeMemoryRewardItemData>
{
	public CommonItemSmallItemGrid? GridItem;

	public RoguelikeMemoryRewardItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnRewardClick));
		BtnBindInfo = list2;
	}

	private void OnBtnRewardClick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int pointItem = value.PointItem;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(pointItem);
		RogueSeasonReward val = Data.Config.Value;
		if (itemCountByConfigId < val.Point)
		{
			return;
		}
		RoguelikeController instance = RoguelikeController.Instance;
		List<int> list = new List<int>();
		RoguelikeMemoryRewardItemData? data = Data;
		int? num;
		if (data == null)
		{
			num = null;
		}
		else
		{
			ref Nullable config = ref data.Config;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				val = config.GetValueOrDefault();
				num = val.Index;
			}
		}
		int? num2 = num;
		list.Add(num2.GetValueOrDefault());
		UniTaskExtensions.ContinueWith<bool>(instance.RoguelikeSeasonRewardReceiveRequest(list), (Action<bool>)((bool task) =>
		{
		}));
	}

	protected override void OnStart()
	{
		if (GridItem == null)
		{
			GridItem = new CommonItemSmallItemGrid();
			GridItem.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		}
		GridItem.SetActive(visibility: false);
	}

	public override void Refresh(RoguelikeMemoryRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int pointItem = value.PointItem;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(pointItem);
		RogueSeasonReward value2 = data.Config.Value;
		bool flag = itemCountByConfigId >= value2.Point;
		if (flag)
		{
			SeasonReward? seasonReward = data.SeasonReward;
			if (seasonReward == null || !seasonReward.IsReceive)
			{
				((UActorComponent)GetButton(4)).SetActive(true, false);
				goto IL_008c;
			}
		}
		((UActorComponent)GetButton(4)).SetActive(false, false);
		goto IL_008c;
		IL_008c:
		GridItem.SetActive(visibility: true);
		RewardConfig instance = RewardConfig.Instance;
		value2 = data.Config.Value;
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(instance.GetDropPackagePreview(value2.DropId));
		TItem data2 = new TItem(new InventoryDefine.GetItemData(list[0].Key, 0), list[0].Value);
		GridItem.Refresh(data2);
		UUIText? text = GetText(1);
		value2 = data.Config.Value;
		text.SetText(value2.Index.ToString(), true);
		((UUIItem)GetSprite(2)).useChangeColor = flag;
		((UUIItem)GetSprite(3)).useChangeColor = flag;
		((UUIItem)GetSprite(3)).SetUIActive(gridIndex != 0);
	}
}
