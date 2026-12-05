using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenActorBehaviorRegistry : IStaticVariableResetter
{
	private static readonly List<(string BehaviorTag, PathDrivenActorBehaviorFactory CreateBehavior)> Entries;

	static PathDrivenActorBehaviorRegistry()
	{
		Entries = new List<(string, PathDrivenActorBehaviorFactory)>();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Entries.Clear();
		RegisterPathDrivenActorBehavior("PathDrivenBehavior.ExplosiveBarrel", (int? ownerPbDataId) => new ExplosiveBarrelPathDrivenBehavior(ownerPbDataId));
		RegisterPathDrivenActorBehavior("PathDrivenBehavior.WaterBoxTransport", (int? ownerPbDataId) => new WaterBoxTransportBehavior(ownerPbDataId));
	}

	public static void ResetStaticDefaultValue()
	{
		Entries.Clear();
	}

	public static void RegisterPathDrivenActorBehavior(string behaviorTag, PathDrivenActorBehaviorFactory createBehavior)
	{
		Entries.Add((behaviorTag, createBehavior));
	}

	public static IPathDrivenActorBehavior? CreatePathDrivenActorBehavior(AActor actor, int? ownerPbDataId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UObject defaultObject = UKuroStaticLibrary.GetDefaultObject(((UnrealUObject)actor).GetClass());
		AActor val = (AActor)(object)((defaultObject is AActor) ? defaultObject : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		foreach (var entry in Entries)
		{
			if (val.ActorHasTag(FNameUtil.GetDynamicFName(entry.BehaviorTag).Value))
			{
				return entry.CreateBehavior(ownerPbDataId);
			}
		}
		return null;
	}
}
