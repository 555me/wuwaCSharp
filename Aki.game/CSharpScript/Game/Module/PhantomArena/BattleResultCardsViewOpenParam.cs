using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena;

public class BattleResultCardsViewOpenParam
{
	public required List<int> CardIdList;

	public Action? CallbackOnClose;

	public required bool IsNewPhantomArenaActivity;
}
