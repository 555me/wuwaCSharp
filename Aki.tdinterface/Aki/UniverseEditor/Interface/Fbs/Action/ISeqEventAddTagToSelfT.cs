using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISeqEventAddTagToSelfT
{
	public List<int> Tags { get; set; }

	public ISeqEventAddTagToSelfT()
	{
		Tags = null;
	}
}
