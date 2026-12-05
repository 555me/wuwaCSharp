using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamByEntitySplineProgressT
{
	public ECommonTargetType Type { get; set; }

	public int Id { get; set; }

	public IModifyActorMaterialParamByEntitySplineProgressT()
	{
		Type = ECommonTargetType.Player;
		Id = 0;
	}
}
