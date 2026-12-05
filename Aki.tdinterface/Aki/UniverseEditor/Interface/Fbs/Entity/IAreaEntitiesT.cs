using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IAreaEntitiesT
{
	public int LevelId { get; set; }

	public int AreaId { get; set; }

	public List<int> EntityIds { get; set; }

	public IAreaEntitiesT()
	{
		LevelId = 0;
		AreaId = 0;
		EntityIds = null;
	}
}
