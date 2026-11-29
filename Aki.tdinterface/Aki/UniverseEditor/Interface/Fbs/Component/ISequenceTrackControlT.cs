using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISequenceTrackControlT
{
	public ETrackControlMode Type { get; set; }

	public string Sequence { get; set; }

	public List<ISequenceTrackControlPointT> ControlPoints { get; set; }

	public ISequenceTrackControlT()
	{
		Type = ETrackControlMode.Sequence;
		Sequence = null;
		ControlPoints = null;
	}
}
