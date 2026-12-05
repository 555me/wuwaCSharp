using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class LinearMoveConfig
{
	public float MinSpeed = 10f;

	public float MaxSpeed = 3500f;

	public void UpdateFromUeData(SMotorRailMove_LinearMove data)
	{
		MinSpeed = data.MinSpeed;
		MaxSpeed = data.MaxSpeed;
	}

	public void DeepCopy(LinearMoveConfig other)
	{
		MinSpeed = other.MinSpeed;
		MaxSpeed = other.MaxSpeed;
	}
}
