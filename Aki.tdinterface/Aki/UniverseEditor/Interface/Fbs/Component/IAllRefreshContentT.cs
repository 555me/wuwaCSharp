using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAllRefreshContentT
{
	public ERefreshContent Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IAllRefreshContentT()
	{
		Type = ERefreshContent.All;
		EntityIds = null;
	}
}
