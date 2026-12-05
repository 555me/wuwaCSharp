using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFunctionT
{
	public string Name { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IFunctionT()
	{
		Name = null;
		Actions = null;
	}
}
