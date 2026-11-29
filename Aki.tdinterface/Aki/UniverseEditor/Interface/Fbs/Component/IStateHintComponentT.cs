using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateHintComponentT
{
	public bool Disabled { get; set; }

	public List<IEntityStateConditionT> ActiveConditions { get; set; }

	public byte NullMask { get; set; }

	public IStateHintComponentT()
	{
		Disabled = false;
		ActiveConditions = null;
		NullMask = 0;
	}
}
