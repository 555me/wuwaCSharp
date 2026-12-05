using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderCardDeleteViewData
{
	HashSet<ECardElement> EnabledElementSet { get; set; }

	Action<HashSet<ECardElement>> DeleteFunc { get; set; }
}
