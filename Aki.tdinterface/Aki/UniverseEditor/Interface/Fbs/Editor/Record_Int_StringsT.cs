using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class Record_Int_StringsT
{
	public int Key { get; set; }

	public List<string> Values { get; set; }

	public Record_Int_StringsT()
	{
		Key = 0;
		Values = null;
	}
}
