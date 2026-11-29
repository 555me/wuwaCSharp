using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideSpecifyDataLayersT
{
	public EHideType Type { get; set; }

	public List<int> DataLayers { get; set; }

	public IHideSpecifyDataLayersT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		DataLayers = null;
	}
}
