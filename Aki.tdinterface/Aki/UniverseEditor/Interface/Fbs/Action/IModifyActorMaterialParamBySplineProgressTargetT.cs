using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressTargetT
{
	public ECommonTargetType Type { get; set; }

	public IModifyActorMaterialParamBySplineProgressTargetT()
	{
		Type = ECommonTargetType.Player;
	}
}
