using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.VehicleStream;

public class RegisterVehicleData : IRegisterVehicleData
{
	public required int VehiclePbDataId { get; set; }

	public required int StartRoadId { get; set; }

	public required int StartRoadIndex { get; set; }

	public required int DestRoadId { get; set; }

	public required int DestIndex { get; set; }

	public required Vector ActorLocation { get; set; }

	public required Rotator ActorRotator { get; set; }

	public required ITrafficNavigationConfig BaseConfig { get; set; }
}
