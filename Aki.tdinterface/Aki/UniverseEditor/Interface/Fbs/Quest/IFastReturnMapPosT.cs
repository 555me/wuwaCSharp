using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFastReturnMapPosT
{
	public string TidTip { get; set; }

	public List<IConditionGroupT> ShowButtonConditionGroup { get; set; }

	public TFastReturnPosUnion DefaultPos { get; set; }

	public List<IConditionReturnPosT> ConditionPositionGroup { get; set; }

	public byte NullMask { get; set; }

	public IFastReturnMapPosT()
	{
		TidTip = null;
		ShowButtonConditionGroup = null;
		DefaultPos = null;
		ConditionPositionGroup = null;
		NullMask = 0;
	}
}
