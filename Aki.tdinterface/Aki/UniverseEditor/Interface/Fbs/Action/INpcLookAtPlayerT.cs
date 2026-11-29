using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtPlayerT
{
	public ECommonTargetType Type { get; set; }

	public INpcLookAtPlayerT()
	{
		Type = ECommonTargetType.Player;
	}
}
