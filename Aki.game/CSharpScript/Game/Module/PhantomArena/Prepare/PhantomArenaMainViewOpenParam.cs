using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public class PhantomArenaMainViewOpenParam : IPhantomArenaMainViewOpenParam
{
	public int ChallengeId { get; set; }

	public EPhantomArenaChildViewName OpenView { get; set; }

	public int ActivityId { get; set; }

	public DeckInfo? RecommendDeck { get; set; }
}
