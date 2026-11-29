using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class Record_Int_ITalkSequenceTransitionsT
{
	public int Key { get; set; }

	public List<ITalkSequenceTransitionT> Values { get; set; }

	public Record_Int_ITalkSequenceTransitionsT()
	{
		Key = 0;
		Values = null;
	}
}
