using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAtomicProcessStoveCoreFallT
{
	public EAtomicProcess Type { get; set; }

	public List<int> SplineEntityIds { get; set; }

	public IAtomicProcessStoveCoreFallT()
	{
		Type = EAtomicProcess.StoveCoreFall;
		SplineEntityIds = null;
	}
}
