using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public sealed class MatchThreeTargetPopParam(IReadOnlyList<LevelGoal> goals, Action onClosed)
{
	public IReadOnlyList<LevelGoal> Goals { get; } = goals;

	public Action OnClosed { get; } = onClosed;
}
