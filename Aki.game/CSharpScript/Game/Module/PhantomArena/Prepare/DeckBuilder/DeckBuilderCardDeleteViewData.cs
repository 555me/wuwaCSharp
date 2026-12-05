using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDeleteViewData : IDeckBuilderCardDeleteViewData
{
	public HashSet<ECardElement> EnabledElementSet { get; set; }

	public Action<HashSet<ECardElement>> DeleteFunc { get; set; }
}
