using System.Collections.Generic;

namespace Aki.Game.NewWorld.MechaScore.UI;

public sealed class MechaScoreFloatTipsParam
{
	public required IReadOnlyList<MechaScoreUiCommand> InitialCommands;

	public required float InitialMultiplier;
}
