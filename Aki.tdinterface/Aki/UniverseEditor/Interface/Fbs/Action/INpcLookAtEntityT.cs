using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtEntityT
{
	public ECommonTargetType Type { get; set; }

	public int EntityId { get; set; }

	public INpcLookAtEntityT()
	{
		Type = ECommonTargetType.Player;
		EntityId = 0;
	}
}
