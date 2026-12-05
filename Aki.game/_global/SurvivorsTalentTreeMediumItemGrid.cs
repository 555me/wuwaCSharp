using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsTalentTreeMediumItemGrid : LoopScrollMediumItemGrid<int>
{
	protected override void OnRefresh(int itemId, bool isSelected, int gridIndex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = SurvivorsRogueConfig.Instance.GetSurvivorsItem(itemId);
		if (itemConfig.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			SurvivorsItem value = itemConfig.Value;
			propMediumItemGrid.BottomTextId = value.Name;
			value = itemConfig.Value;
			propMediumItemGrid.IconPath = value.Icon;
			value = itemConfig.Value;
			propMediumItemGrid.QualityId = value.Quality;
			PropMediumItemGrid parameters = propMediumItemGrid;
			Apply(parameters);
			BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
			{
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				SurvivorsRogueItemCard survivorsRogueItemCard = new SurvivorsRogueItemCard
				{
					Type = ESurvivorsRogueItemType.Normal,
					Id = itemId,
					Index = gridIndex
				};
				SurvivorsItem value2 = itemConfig.Value;
				survivorsRogueItemCard.QualityId = value2.Quality;
				value2 = itemConfig.Value;
				survivorsRogueItemCard.TitleId = value2.Name;
				value2 = itemConfig.Value;
				survivorsRogueItemCard.DescId = value2.Desc;
				survivorsRogueItemCard.UseToggle = false;
				survivorsRogueItemCard.IsLevelUp = false;
				SurvivorsRogueItemCard param = survivorsRogueItemCard;
				UiManager.Instance.OpenView(EUiViewName.SurvivorsCardTips, param);
			});
			BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		}
	}
}
