using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.ItemReward;
using UnrealEngine;

internal sealed class DiceGameSettlementSmallRewardGrid : LoopScrollSmallItemGrid<RewardItemData>
{
	private readonly Func<IReadOnlyList<RewardItemData>> GetPreviewItems;

	internal DiceGameSettlementSmallRewardGrid(Func<IReadOnlyList<RewardItemData>> getPreviewItems)
	{
		GetPreviewItems = getPreviewItems;
	}

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			DiceGameUiDialog.OpenRewardTips(GetPreviewItems(), GridIndex);
		});
	}

	protected override void OnRefresh(RewardItemData data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		string iconSprite = data.GetConfig().IconSprite;
		bool flag = !string.IsNullOrEmpty(iconSprite);
		string itemSmallGridQualityBg = DiceGameUtil.GetItemSmallGridQualityBg(data.ConfigId);
		Apply(new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ConfigId,
			SpriteIconPath = (flag ? iconSprite : null),
			IsIconHide = (flag ? new bool?(true) : ((bool?)null)),
			QualityIcon = (string.IsNullOrEmpty(itemSmallGridQualityBg) ? null : itemSmallGridQualityBg),
			IsTimeFlagVisible = data.GetShowTimeFlag(),
			BottomText = $"x{data.Count}"
		});
	}
}
