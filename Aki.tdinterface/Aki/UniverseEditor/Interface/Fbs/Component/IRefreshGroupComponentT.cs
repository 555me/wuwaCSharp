using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshGroupComponentT
{
	public bool Disabled { get; set; }

	public List<int> EntityIds { get; set; }

	public TRefreshContentUnion RefreshContent { get; set; }

	public TRefreshRuleUnion RefreshRule { get; set; }

	public IStateChangeConfigT StateChangeConfig { get; set; }

	public byte NullMask { get; set; }

	public IRefreshGroupComponentT()
	{
		Disabled = false;
		EntityIds = null;
		RefreshContent = null;
		RefreshRule = null;
		StateChangeConfig = null;
		NullMask = 0;
	}
}
