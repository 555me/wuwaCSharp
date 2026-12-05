using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderQuicklyBuildViewData : IDeckBuilderQuicklyBuildViewData
{
	public int ActivityId { get; set; }

	public Action<DeckInfo> ConfirmCallback { get; set; }
}
