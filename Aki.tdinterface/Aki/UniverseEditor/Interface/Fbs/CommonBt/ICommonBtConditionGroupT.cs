using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtConditionGroupT
{
	public EConditionCount Type { get; set; }

	public List<ICommonBtConditionInfoT> Conditions { get; set; }

	public ICommonBtConditionGroupT()
	{
		Type = EConditionCount.All;
		Conditions = null;
	}
}
