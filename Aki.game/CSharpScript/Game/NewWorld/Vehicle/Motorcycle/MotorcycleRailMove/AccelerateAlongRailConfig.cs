using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class AccelerateAlongRailConfig
{
	public readonly CommonConfig CommonConfig = new CommonConfig();

	public readonly LinearMoveConfig LinearMoveConfig = new LinearMoveConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig_AccelerateAlongRail data)
	{
		CommonConfig.UpdateFromUeData(data.CommonConfig);
		LinearMoveConfig.UpdateFromUeData(data.LinearMove);
	}

	public void DeepCopy(AccelerateAlongRailConfig other)
	{
		CommonConfig.DeepCopy(other.CommonConfig);
		LinearMoveConfig.DeepCopy(other.LinearMoveConfig);
	}
}
