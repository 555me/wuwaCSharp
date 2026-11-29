namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleNewSplineMoveTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public TTargetVehicleUnion TargetVehicle { get; set; }

	public bool IsLookDir { get; set; }

	public byte NullMask { get; set; }

	public IVehicleNewSplineMoveTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		TargetVehicle = null;
		IsLookDir = false;
		NullMask = 0;
	}
}
