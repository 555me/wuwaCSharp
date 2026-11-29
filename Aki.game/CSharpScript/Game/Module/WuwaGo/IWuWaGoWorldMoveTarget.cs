using CSharpScript.Game.Module.WuwaGo.Model;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoWorldMoveTarget
{
	WuWaGoBaseUnit? Unit { get; }

	AActor? Actor { get; }

	Vector? FromWorldPosition { get; }

	Vector? ToWorldPosition { get; }
}
