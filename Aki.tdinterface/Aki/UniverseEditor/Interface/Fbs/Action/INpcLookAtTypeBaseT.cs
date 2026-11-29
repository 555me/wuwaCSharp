using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtTypeBaseT
{
	public ECommonTargetType Type { get; set; }

	public INpcLookAtTypeBaseT()
	{
		Type = ECommonTargetType.Player;
	}
}
