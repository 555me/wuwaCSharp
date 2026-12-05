using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IHideRangeInfoT
{
	public string Path { get; set; }

	public List<int> HideRangeEntities { get; set; }

	public List<int> HideRangeLevelPlay { get; set; }

	public List<int> ShowRangeEntities { get; set; }

	public List<int> ShowRangeLevelPlay { get; set; }

	public IHideRangeInfoT()
	{
		Path = null;
		HideRangeEntities = null;
		HideRangeLevelPlay = null;
		ShowRangeEntities = null;
		ShowRangeLevelPlay = null;
	}
}
