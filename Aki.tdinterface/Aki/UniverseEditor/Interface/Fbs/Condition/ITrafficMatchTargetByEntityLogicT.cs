using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITrafficMatchTargetByEntityLogicT
{
	public ETrafficMatchTargetType Type { get; set; }

	public List<EEntityLogic> EntityLogicTypes { get; set; }

	public ITrafficMatchTargetByEntityLogicT()
	{
		Type = ETrafficMatchTargetType.MatchByEntityLogic;
		EntityLogicTypes = null;
	}
}
