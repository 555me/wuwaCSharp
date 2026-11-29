using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaReportDeckUpdateContext
{
	public required int ActivityId;

	public required DeckInfo DeckInfo;

	public required EPhantomArenaReportDeckOperation Operation;

	public required Dictionary<int, int> QuicklyBuildDeckUseTimes;

	public required int LastQuicklyBuildId;
}
