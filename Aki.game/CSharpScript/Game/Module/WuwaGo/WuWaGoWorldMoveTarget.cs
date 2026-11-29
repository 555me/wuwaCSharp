using CSharpScript.Game.Module.WuwaGo.Model;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoWorldMoveTarget : IWuWaGoWorldMoveTarget
{
	public WuWaGoBaseUnit? Unit { get; init; }

	public AActor? Actor { get; init; }

	public Vector? FromWorldPosition { get; init; }

	public Vector? ToWorldPosition { get; init; }
}
