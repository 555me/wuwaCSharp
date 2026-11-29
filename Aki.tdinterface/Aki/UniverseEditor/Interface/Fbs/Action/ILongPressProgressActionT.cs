using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressProgressActionT
{
	public float Percentage { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public ILongPressProgressActionT()
	{
		Percentage = 0f;
		Actions = null;
	}
}
