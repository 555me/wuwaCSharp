using CSharpScript.Game.Module.PhantomArena.Battle.View;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;

public class PhantomArenaLogicFactory
{
	public static PhantomArenaCardLogic CreateLogic(PhantomArenaCard card, EPhantomArenaCardType type, PhantomArenaBattleProxy viewProxy)
	{
		return type switch
		{
			EPhantomArenaCardType.Normal => (PhantomArenaCardLogic)new PhantomArenaNormalLogic(card, viewProxy), 
			EPhantomArenaCardType.Field => new PhantomArenaFieldLogic(card, viewProxy), 
			EPhantomArenaCardType.Tool => new PhantomArenaToolLogic(card, viewProxy), 
			_ => new PhantomArenaNormalLogic(card, viewProxy), 
		};
	}
}
