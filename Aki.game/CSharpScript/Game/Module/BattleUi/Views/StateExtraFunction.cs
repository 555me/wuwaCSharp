using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.BattleUi.Views;

public static class StateExtraFunction
{
	public static ExtraItemParams? GetExtraItemParamsByCreatureData(CreatureDataComponent? creatureDataComp)
	{
		if (creatureDataComp == null)
		{
			return null;
		}
		AttributeComponent? attributeComponent = creatureDataComp.GetAttributeComponent();
		int valueOrDefault = ((attributeComponent != null) ? attributeComponent.MoraleLevel : ((int?)null)).GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			return new MoraleLevelItemParams
			{
				Type = EExtraItemType.MoraleLevel,
				ResourceId = "UiItem_MonsterMoraleLevel",
				MoraleLevel = valueOrDefault,
				Creator = () =>
				{
					MoraleMonsterLevelItem moraleMonsterLevelItem = new MoraleMonsterLevelItem();
					moraleMonsterLevelItem.InitExtraItemType(EExtraItemType.MoraleLevel);
					return moraleMonsterLevelItem;
				}
			};
		}
		int honamiStoryLevel = creatureDataComp.HonamiStoryLevel;
		if (honamiStoryLevel != 0)
		{
			return new HonamiStoryLevelItemParams
			{
				Type = EExtraItemType.HonamiStoryLevel,
				ResourceId = "UiItem_HonamiStoryMainTipLevel",
				HonamiStoryLevel = honamiStoryLevel,
				Creator = () =>
				{
					HonamiStoryMonsterLevelItem honamiStoryMonsterLevelItem = new HonamiStoryMonsterLevelItem();
					honamiStoryMonsterLevelItem.InitExtraItemType(EExtraItemType.HonamiStoryLevel);
					return honamiStoryMonsterLevelItem;
				}
			};
		}
		AttributeComponent? attributeComponent2 = creatureDataComp.GetAttributeComponent();
		int valueOrDefault2 = ((attributeComponent2 != null) ? attributeComponent2.FlagChallengeMonsterLevel : ((int?)null)).GetValueOrDefault();
		if (valueOrDefault2 != 0)
		{
			return new FlagChallengeLevelItemParams
			{
				Type = EExtraItemType.FlagChallengeLevel,
				ResourceId = "UiItem_MonsterFlagChallengeLevel",
				FlagChallengeLevel = valueOrDefault2,
				Creator = () =>
				{
					FlagChallengeMonsterLevelItem flagChallengeMonsterLevelItem = new FlagChallengeMonsterLevelItem();
					flagChallengeMonsterLevelItem.InitExtraItemType(EExtraItemType.FlagChallengeLevel);
					return flagChallengeMonsterLevelItem;
				}
			};
		}
		return null;
	}
}
