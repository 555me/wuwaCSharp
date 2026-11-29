using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IWoodenBoxProliferatePositionListT
{
	public EWoodenBoxProliferateSpawnType Type { get; set; }

	public List<IVectorInfoT> Positions { get; set; }

	public IWoodenBoxProliferatePositionListT()
	{
		Type = EWoodenBoxProliferateSpawnType.RandomInRange;
		Positions = null;
	}
}
