using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISequenceTrackControl_SetValue
{
	public ETrackControlMode Type;

	public string Sequence;

	public List<ISequenceTrackControlPoint> ControlPoints;
}
