using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicActionByHitTypeT
{
	public EHitLogicType Type { get; set; }

	public List<IActionByHitTypeConfigT> Configs { get; set; }

	public IHitLogicActionByHitTypeT()
	{
		Type = EHitLogicType.ChangeNextState;
		Configs = null;
	}
}
