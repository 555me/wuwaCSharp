using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena;

public class BattleResultViewOpenParam
{
	public required PhantomBattleBoardSettleNotify Result;

	public Action<bool>? CallbackOnClose;
}
