using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IDynamicSummonGongduolaConfigT
{
	public int LevelId { get; set; }

	public int Radius { get; set; }

	public List<IDynamicSummonGongduolaPointT> SummonPoints { get; set; }

	public IDynamicSummonGongduolaConfigT()
	{
		LevelId = 0;
		Radius = 0;
		SummonPoints = null;
	}
}
