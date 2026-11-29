using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IDarkTideSpotDrawResultT
{
	public List<IDarkTideSpotDrawSpotT> Spots { get; set; }

	public List<int> PoisonCircleGroups { get; set; }

	public int Seed { get; set; }

	public IDarkTideSpotDrawResultT()
	{
		Spots = null;
		PoisonCircleGroups = null;
		Seed = 0;
	}
}
