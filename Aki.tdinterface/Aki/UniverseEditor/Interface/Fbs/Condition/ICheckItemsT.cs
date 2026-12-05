using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckItemsT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public List<IItemConfigT> Items { get; set; }

	public ICheckItemsT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Items = null;
	}
}
