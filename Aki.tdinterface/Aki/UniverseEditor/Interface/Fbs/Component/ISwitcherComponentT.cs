using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISwitcherComponentT
{
	public bool Disabled { get; set; }

	public string Content { get; set; }

	public string Icon { get; set; }

	public List<IActionInfoT> OnActions { get; set; }

	public List<IActionInfoT> OffActions { get; set; }

	public byte NullMask { get; set; }

	public ISwitcherComponentT()
	{
		Disabled = false;
		Content = null;
		Icon = null;
		OnActions = null;
		OffActions = null;
		NullMask = 0;
	}
}
