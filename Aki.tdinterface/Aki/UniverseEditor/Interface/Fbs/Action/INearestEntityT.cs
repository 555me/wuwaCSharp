using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INearestEntityT
{
	public ETeleportType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public INearestEntityT()
	{
		Type = ETeleportType.FixedPos;
		EntityIds = null;
	}
}
