using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenjuConfigT
{
	public ERenjuController Controller { get; set; }

	public ERenjuOrder Order { get; set; }

	public int RenjuCount { get; set; }

	public List<int> EntityIds { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IRenjuConfigT()
	{
		Controller = ERenjuController.Computer;
		Order = ERenjuOrder.Order0;
		RenjuCount = 0;
		EntityIds = null;
		Actions = null;
		NullMask = 0;
	}
}
