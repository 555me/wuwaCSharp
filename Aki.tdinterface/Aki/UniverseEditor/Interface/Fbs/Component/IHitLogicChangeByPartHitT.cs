using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeByPartHitT
{
	public EHitLogicType Type { get; set; }

	public List<IPartHitConfigT> PartHitConfig { get; set; }

	public IHitLogicChangeByPartHitT()
	{
		Type = EHitLogicType.ChangeNextState;
		PartHitConfig = null;
	}
}
