using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.VehicleStream;

public interface IRegisterVehicleData
{
	int VehiclePbDataId { get; }

	int StartRoadId { get; }

	int StartRoadIndex { get; }

	int DestRoadId { get; }

	int DestIndex { get; }

	Vector ActorLocation { get; }

	Rotator ActorRotator { get; }

	ITrafficNavigationConfig BaseConfig { get; }
}
