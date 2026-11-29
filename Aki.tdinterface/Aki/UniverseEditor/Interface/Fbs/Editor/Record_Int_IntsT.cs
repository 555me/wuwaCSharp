using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class Record_Int_IntsT
{
	public int Key { get; set; }

	public List<int> Values { get; set; }

	public Record_Int_IntsT()
	{
		Key = 0;
		Values = null;
	}
}
