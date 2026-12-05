using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

internal class RewardItem : GridProxyAbstract<int>
{
	private int Id;

	private readonly SmallItemGrid RewardItemGrid = new SmallItemGrid();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RewardItemGrid.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _, bool isOn, EToggleState toggleState) => false);
		RewardItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			Nullable scoreRewardById = VillageInfrConfig.Instance.GetScoreRewardById(Id);
			int rewardScore = VillageInfrModel.Instance.GetRewardScore();
			InfrV2ScoreReward value = scoreRewardById.Value;
			bool flag = rewardScore >= value.Score;
			if (!VillageInfrModel.Instance.IsScoreRewardReceived(Id) & flag)
			{
				UniTaskExtensions.Forget<bool>(VillageInfrController.Instance.RequestInfrV2ScoreReward());
			}
			else
			{
				TItem? tItem = callbackParameter.Data as TItem?;
				ItemController.Instance.OpenItemTipsByItemId(tItem.Value.ItemData.ItemId);
			}
		});
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Id = data;
		Nullable scoreRewardById = VillageInfrConfig.Instance.GetScoreRewardById(Id);
		RewardConfig instance = RewardConfig.Instance;
		InfrV2ScoreReward value = scoreRewardById.Value;
		TItem tItem = instance.GetDropPackagePreviewItemList(value.DropId)[0];
		int rewardScore = VillageInfrModel.Instance.GetRewardScore();
		value = scoreRewardById.Value;
		bool flag = rewardScore >= value.Score;
		bool flag2 = VillageInfrModel.Instance.IsScoreRewardReceived(Id);
		RewardItemGrid.Apply(new PropSmallItemGrid
		{
			Data = tItem,
			ItemConfigId = tItem.ItemData.ItemId,
			IsReceivedVisible = flag2,
			IsRedDotVisible = (flag && !flag2),
			IsReceivableVisible = (flag && !flag2),
			BottomText = tItem.Count.ToString()
		});
		UUIText? text = GetText(1);
		value = scoreRewardById.Value;
		text.SetText(value.Score.ToString(), true);
	}
}
