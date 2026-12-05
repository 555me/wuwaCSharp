using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Interface;

public class GraphSplineResult : IGraphSplineResult
{
	public required EGraphSplineMode Mode { get; set; }

	public AActor? Actor { get; set; }

	public required List<USplineComponent> SplineComponents { get; set; }

	public required int EffectHandle { get; set; }
}
