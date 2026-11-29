using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICombinedVisibleGroupComponentT
{
	public bool Disabled { get; set; }

	public List<int> AreaIds { get; set; }

	public bool IncludeSubArea { get; set; }

	public List<int> EntityIds { get; set; }

	public byte NullMask { get; set; }

	public ICombinedVisibleGroupComponentT()
	{
		Disabled = false;
		AreaIds = null;
		IncludeSubArea = false;
		EntityIds = null;
		NullMask = 0;
	}
}
