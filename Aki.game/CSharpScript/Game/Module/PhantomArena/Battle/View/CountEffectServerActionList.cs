using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class CountEffectServerActionList : ICountEffectServerActionList, IServerAction
{
	public List<TServerAction> ActionList { get; set; }

	public EServerActionType Type { get; set; }

	public List<int> CardIdList { get; set; }
}
