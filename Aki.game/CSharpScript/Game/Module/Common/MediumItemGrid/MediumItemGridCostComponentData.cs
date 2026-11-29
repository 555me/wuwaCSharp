using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class MediumItemGridCostComponentData
{
	public required int Cost;

	public required FColor Color;

	public string? Text;

	public int? BeforeCost;

	public Nullable BeforeColor;
}
