using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionEnableConfigT
{
	public List<TMonsterNpcInteractionConfigUnion> Interactions { get; set; }

	public IMonsterNpcInteractionEnableConfigT()
	{
		Interactions = null;
	}
}
