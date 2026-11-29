using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineRoleBuffT
{
	public int RoleId { get; set; }

	public List<long> BuffIds { get; set; }

	public IShowTimelineRoleBuffT()
	{
		RoleId = 0;
		BuffIds = null;
	}
}
