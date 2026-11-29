using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionPreOptionT
{
	public ETalkOptionPreConditionType Type { get; set; }

	public List<int> PreOptions { get; set; }

	public ITalkOptionPreOptionT()
	{
		Type = ETalkOptionPreConditionType.PreOption;
		PreOptions = null;
	}
}
