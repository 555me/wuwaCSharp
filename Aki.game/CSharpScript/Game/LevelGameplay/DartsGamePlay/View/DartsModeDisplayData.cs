using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsModeDisplayData
{
	public required EDartsMode Mode { get; init; }

	public int? LevelId { get; init; }

	public required int InitialScore { get; init; }

	public required int RoundLimit { get; init; }

	public string? SkillDescriptionTextId { get; init; }

	public required List<DartsRewardItem> RewardPreview { get; init; }

	public required bool IsDefaultUnlocked { get; init; }

	public required bool IsUnlocked { get; init; }

	public required bool IsCompleted { get; init; }

	public string? LockedDescTextId { get; init; }
}
