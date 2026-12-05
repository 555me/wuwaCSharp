using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaMainViewOpenParam
{
	int ChallengeId { get; set; }

	EPhantomArenaChildViewName OpenView { get; set; }

	int ActivityId { get; set; }

	DeckInfo? RecommendDeck { get; set; }
}
