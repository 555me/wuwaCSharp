using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMismatchCastConfigT
{
	public List<IMismatchSequenceT> MismatchSequence { get; set; }

	public byte NullMask { get; set; }

	public IMismatchCastConfigT()
	{
		MismatchSequence = null;
		NullMask = 0;
	}
}
