using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IBlueprintConfigT
{
	public List<Record_String_IBlueprintItemT> BlueprintConfig { get; set; }

	public IBlueprintConfigT()
	{
		BlueprintConfig = null;
	}
}
