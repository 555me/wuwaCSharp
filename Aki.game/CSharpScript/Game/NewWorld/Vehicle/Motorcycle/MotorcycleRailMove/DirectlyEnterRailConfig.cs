using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class DirectlyEnterRailConfig
{
	public readonly CommonConfig CommonConfig = new CommonConfig();

	public float MaxAbsorbDist = 100f;

	public readonly EnterRailCondition EnterRailCondition = new EnterRailCondition();

	public readonly LinearMoveConfig LinearMoveConfig = new LinearMoveConfig();

	public void UpdateFromUeData(SMotorRailMoveConfig_DirectlyEnterRail data)
	{
		CommonConfig.UpdateFromUeData(data.CommonConfig);
		MaxAbsorbDist = data.MaxAbsorbDist;
		EnterRailCondition.UpdateFromUeData(data.EnterCondition);
		LinearMoveConfig.UpdateFromUeData(data.LinearMove);
	}

	public void DeepCopy(DirectlyEnterRailConfig other)
	{
		CommonConfig.DeepCopy(other.CommonConfig);
		MaxAbsorbDist = other.MaxAbsorbDist;
		EnterRailCondition.DeepCopy(other.EnterRailCondition);
		LinearMoveConfig.DeepCopy(other.LinearMoveConfig);
	}
}
