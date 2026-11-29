using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IForwardFrontReboundT
{
	public EReboundOptionType Type { get; set; }

	public IVectorInfoT ReboundPoint { get; set; }

	public IForwardFrontReboundT()
	{
		Type = EReboundOptionType.ForwardFront;
		ReboundPoint = null;
	}
}
