using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolT
{
	public bool Disabled { get; set; }

	public int SplineEntityId { get; set; }

	public List<int> SplineEntityIds { get; set; }

	public bool IsCircle { get; set; }

	public List<IPatrolActionT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IPatrolT()
	{
		Disabled = false;
		SplineEntityId = 0;
		SplineEntityIds = null;
		IsCircle = false;
		Actions = null;
		NullMask = 0;
	}
}
