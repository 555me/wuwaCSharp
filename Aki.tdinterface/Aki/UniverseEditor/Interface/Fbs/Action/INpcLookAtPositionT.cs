using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtPositionT
{
	public ECommonTargetType Type { get; set; }

	public IVectorInfoT Position { get; set; }

	public INpcLookAtPositionT()
	{
		Type = ECommonTargetType.Player;
		Position = null;
	}
}
