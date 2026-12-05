using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOverrideAbpAnimSchemeT
{
	public List<IOverrideAbpAnimSchemeConfigT> OverrideConfigs { get; set; }

	public IOverrideAbpAnimSchemeT()
	{
		OverrideConfigs = null;
	}
}
