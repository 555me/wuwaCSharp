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
		}
		return composeMap;
	}
}
