using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamByPlayerSplineProgressT
{
	public ECommonTargetType Type { get; set; }

	public IModifyActorMaterialParamByPlayerSplineProgressT()
	{
		Type = ECommonTargetType.Player;
	}
}
