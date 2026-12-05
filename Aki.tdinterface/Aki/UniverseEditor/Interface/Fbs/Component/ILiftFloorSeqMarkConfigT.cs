using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILiftFloorSeqMarkConfigT
{
	public string SequencePath { get; set; }

	public List<ILiftFloorSeqMarkT> FloorMarks { get; set; }

	public ILiftFloorSeqMarkConfigT()
	{
		SequencePath = null;
		FloorMarks = null;
	}
}
