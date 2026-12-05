using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineBuffT
{
	public EShowTimelineType Type { get; set; }

	public List<long> BuffIds { get; set; }

	public List<IShowTimelineRoleBuffT> RoleBuffs { get; set; }

	public byte NullMask { get; set; }

	public IShowTimelineBuffT()
	{
		Type = EShowTimelineType.Checkpoint;
		BuffIds = null;
		RoleBuffs = null;
		NullMask = 0;
	}
}
