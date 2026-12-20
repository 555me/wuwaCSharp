using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsPrepareSnapshot
{
	public required int MachineEntityId { get; init; }

	public required int HelpId { get; init; }

	public required int LevelGroupId { get; init; }

	public required int MapMarkId { get; init; }

	public string? TitleTextId { get; init; }

	public required EDartsPrepareLayoutMode LayoutMode { get; init; }

	public required bool IsFirstChallenge { get; init; }

	public required List<DartsOpponentDisplayData> Opponents { get; init; }

	public required List<DartsDartDisplayData> Darts { get; init; }

	public required List<DartsModeDisplayData> Modes { get; init; }

	public required string SelectedOpponentId { get; init; }

	public int? SelectedDartId { get; init; }

	public required EDartsMode SelectedMode { get; init; }

	public int? SelectedLevelId { get; init; }

	public required List<DartsRewardItem> RewardPreview { get; init; }

	public required bool IsRewardClaimed { get; init; }

	public required EDartsPrepareStartState StartState { get; init; }

	public string? ErrorTextId { get; init; }
}
