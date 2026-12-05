using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderQuicklyBuildViewData
{
	int ActivityId { get; set; }

	Action<DeckInfo> ConfirmCallback { get; set; }
}
