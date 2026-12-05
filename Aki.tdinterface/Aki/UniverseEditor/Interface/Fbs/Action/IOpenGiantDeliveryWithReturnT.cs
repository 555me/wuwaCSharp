using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenGiantDeliveryWithReturnT
{
	public ESystemType Type { get; set; }

	public EGiantEcoType EcoType { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenGiantDeliveryWithReturnT()
	{
		Type = ESystemType.Shop;
		EcoType = EGiantEcoType.Fire;
		ReturnVar = null;
	}
}
