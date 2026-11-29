using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsDartDisplayData
{
	public required int DartItemId { get; init; }

	public int RelatedItemId { get; init; }

	public required string NameTextId { get; init; }

	public required string DescriptionTextId { get; init; }

	public required string IconPath { get; init; }

	public required int QualityId { get; init; }

	public int? AccessPathId { get; init; }

	public required List<DartsDisplayAbility> DisplayAbilities { get; init; }

	public required bool IsUnlocked { get; init; }

	public required bool IsNew { get; init; }
}
