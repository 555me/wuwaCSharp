using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Online;

public class IOfflineEntityComponentConfigT
{
	public List<EComponent> Components { get; set; }

	public IOfflineEntityComponentConfigT()
	{
		Components = null;
	}
}
