using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public interface IServerAction
{
	List<TServerAction> ActionList { get; set; }

	EServerActionType Type { get; set; }
}
