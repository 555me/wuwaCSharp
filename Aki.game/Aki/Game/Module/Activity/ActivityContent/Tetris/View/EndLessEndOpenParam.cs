using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public record EndLessEndOpenParam
{
	public int Score { get; init; }

	public bool IsNewRecord { get; init; }

	public bool IsQuit { get; init; }

	public bool IsAutoClose { get; init; }

	public List<RewardItemData>? Rewards { get; init; }
}
