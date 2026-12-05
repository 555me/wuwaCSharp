using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

public readonly struct PiecePrototype(IReadOnlyList<IPieceComponent> components, EPieceCaps caps, int energy, int score)
{
	public readonly IReadOnlyList<IPieceComponent> Components = components;

	public readonly EPieceCaps Caps = caps;

	public readonly int Energy = energy;

	public readonly int Score = score;
}
