using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomEntityRefreshContentT
{
	public ERefreshContent Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IRandomEntityRefreshContentT()
	{
		Type = ERefreshContent.All;
		EntityIds = null;
	}
}
