using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class ParabolaMoveConfig
{
	public float GravityAccelerationAbs = 980f;

	public float Duration = 0.5f;

	public float MinSpeedAlongRail = 10f;

	public float MaxSpeedAlongRail = 3500f;

	public void UpdateFromUeData(SMotorRailMove_ParabolaMove data)
	{
		GravityAccelerationAbs = data.GravityAccelerationAbs;
		Duration = data.Duration;
		MinSpeedAlongRail = data.MinSpeedAlongRail;
		MaxSpeedAlongRail = data.MaxSpeedAlongRail;
	}

	public void DeepCopy(ParabolaMoveConfig other)
	{
		GravityAccelerationAbs = other.GravityAccelerationAbs;
		Duration = other.Duration;
		MinSpeedAlongRail = other.MinSpeedAlongRail;
		MaxSpeedAlongRail = other.MaxSpeedAlongRail;
	}
}
