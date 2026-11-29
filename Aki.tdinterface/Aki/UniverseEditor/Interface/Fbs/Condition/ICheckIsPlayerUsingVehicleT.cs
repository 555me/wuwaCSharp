using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsPlayerUsingVehicleT
{
	public EVehicleConditionType Type { get; set; }

	public EVehicleType VehicleType { get; set; }

	public bool CheckType { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public byte NullMask { get; set; }

	public ICheckIsPlayerUsingVehicleT()
	{
		Type = EVehicleConditionType.UsingVehicle;
		VehicleType = EVehicleType.Gongduola;
		CheckType = false;
		OnlinePlayerConditionTargetOption = null;
		NullMask = 0;
	}
}
