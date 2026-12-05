using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchSpecificBpT
{
	public EEntityMatchType Type { get; set; }

	public List<string> SpecificBpList { get; set; }

	public IEntityMatchSpecificBpT()
	{
		Type = EEntityMatchType.Player;
		SpecificBpList = null;
	}
}
