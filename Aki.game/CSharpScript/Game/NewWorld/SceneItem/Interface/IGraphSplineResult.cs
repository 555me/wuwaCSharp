using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Interface;

public interface IGraphSplineResult
{
	EGraphSplineMode Mode { get; set; }

	AActor? Actor { get; set; }

	List<USplineComponent> SplineComponents { get; set; }

	int EffectHandle { get; set; }
}
