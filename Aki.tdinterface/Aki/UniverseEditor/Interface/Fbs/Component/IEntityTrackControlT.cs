using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityTrackControlT
{
	public ETrackControlMode Type { get; set; }

	public int EntityId { get; set; }

	public List<IEntityTrackControlPointT> ControlPoints { get; set; }

	public IEntityTrackControlT()
	{
		Type = ETrackControlMode.Sequence;
		EntityId = 0;
		ControlPoints = null;
	}
}
