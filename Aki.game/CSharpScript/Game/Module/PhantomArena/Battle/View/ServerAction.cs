using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class ServerAction : IServerAction
{
	public List<TServerAction> ActionList { get; set; }

	public EServerActionType Type { get; set; }
}
