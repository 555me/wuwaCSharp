using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisSelectGroupData
{
	public int GroupId { get; init; }

	public required List<int> ChallengeIds { get; init; }
}
