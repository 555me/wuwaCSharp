using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public class ActivityGameplayEntityDefine
{
	[StaticVariableRuleIgnore]
	private static Dictionary<EActivityEntityKind, IActivityEntityComposition>? composeMap;

	public static Dictionary<EActivityEntityKind, IActivityEntityComposition> GetActivityEntityComposeMap()
	{
		if (composeMap == null)
		{
			composeMap = new Dictionary<EActivityEntityKind, IActivityEntityComposition> { [EActivityEntityKind.DangoBrawlDango] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DangoBrawlDataComponent),
					typeof(DangoAttributeComponent),
					typeof(DangoBrawlActorComponent),
					typeof(DangoBrawlMontageComponent)
				}
			} };
			composeMap[EActivityEntityKind.DiceGamePlayer] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DiceGamePlayerDataComponent),
					typeof(DiceGamePlayerViewComponent)
				}
			};
			composeMap[EActivityEntityKind.DiceGameDice] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DiceGameDiceDataComponent),
					typeof(DiceGameDiceViewComponent),
					typeof(DiceGameDiceEffectComponent)
				}
			};
			composeMap[EActivityEntityKind.DiceGameBadge] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DiceGameBadgeDataComponent),
					typeof(DiceGameBadgeViewComponent)
				}
			};
			composeMap[EActivityEntityKind.DiceGameCoreBadge] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DiceGameBadgeDataComponent),
					typeof(DiceGameCoreBadgeViewComponent)
				}
			};
			composeMap[EActivityEntityKind.DiceGameWeather] = new ActivityEntityComposition
			{
				Components = new List<Type>
				{
					typeof(DiceGameWeatherDataComponent),
					typeof(DiceGameWeatherViewComponent)
				}
			};
		}
		return composeMap;
	}
}
