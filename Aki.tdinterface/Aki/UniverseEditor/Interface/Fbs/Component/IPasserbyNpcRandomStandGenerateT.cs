using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcRandomStandGenerateT
{
	public EPasserbyNpcGenerateType Type { get; set; }

	public IPasserbyNpcSelfSpawnCenterPosT SpawnCenterPos { get; set; }

	public List<IPasserbyNpcRandomGroupT> Groups { get; set; }

	public IPasserbyNpcRandomStandGenerateT()
	{
		Type = EPasserbyNpcGenerateType.RandomStand;
		SpawnCenterPos = null;
		Groups = null;
	}
}
