using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnEntityStateChangeAttachTimingT
{
	public EAttachTimingType Type { get; set; }

	public List<IAttachTimingEntityStateConfigT> StateConfigs { get; set; }

	public IOnEntityStateChangeAttachTimingT()
	{
		Type = EAttachTimingType.Default;
		StateConfigs = null;
	}
}
