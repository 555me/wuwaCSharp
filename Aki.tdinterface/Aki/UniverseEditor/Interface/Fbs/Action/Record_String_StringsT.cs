using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class Record_String_StringsT
{
	public string Key { get; set; }

	public List<string> Values { get; set; }

	public Record_String_StringsT()
	{
		Key = null;
		Values = null;
	}
}
