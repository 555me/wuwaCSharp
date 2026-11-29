using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineRoleStateT
{
	public int RoleId { get; set; }

	public ITransformT Transform { get; set; }

	public List<int> Attributes { get; set; }

	public List<int> Buffs { get; set; }

	public List<long> BuffIds { get; set; }

	public List<string> BuffDebugNames { get; set; }

	public List<string> Tags { get; set; }

	public IShowTimelineRoleStateT()
	{
		RoleId = 0;
		Transform = null;
		Attributes = null;
		Buffs = null;
		BuffIds = null;
		BuffDebugNames = null;
		Tags = null;
	}
}
