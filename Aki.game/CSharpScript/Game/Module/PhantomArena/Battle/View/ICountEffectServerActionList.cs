using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public interface ICountEffectServerActionList : IServerAction
{
	List<int> CardIdList { get; set; }
}
