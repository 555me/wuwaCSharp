using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchDynamicT
{
	public EEntityMatchType Type { get; set; }

	public List<IDynamicEntityMatchT> MatchEntity { get; set; }

	public IEntityMatchDynamicT()
	{
		Type = EEntityMatchType.Player;
		MatchEntity = null;
	}
}
