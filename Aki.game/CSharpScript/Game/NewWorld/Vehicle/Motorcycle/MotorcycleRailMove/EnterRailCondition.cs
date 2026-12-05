using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class EnterRailCondition
{
	public float MaxAngleBetweenForwardAndRailTangent = 90f;

	public float MaxAngleBetweenUpAndRailUp = 90f;

	public float MaxAngleBetweenVelocityAndRailTangent = 90f;

	public float MinRailLenLeftAfterEnterRail = 100f;

	public float MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent = 90f;

	public void UpdateFromUeData(SMotorRailMove_EnterRailCondition data)
	{
		MaxAngleBetweenForwardAndRailTangent = data.MaxAngleBetweenForwardAndRailTangent;
		MaxAngleBetweenUpAndRailUp = data.MaxAngleBetweenUpAndRailUp;
		MaxAngleBetweenVelocityAndRailTangent = data.MaxAngleBetweenVelocityAndRailTangent;
		MinRailLenLeftAfterEnterRail = data.MinRailLenLeftAfterEnterRail;
		MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent = data.MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent;
	}

	public void DeepCopy(EnterRailCondition other)
	{
		MaxAngleBetweenForwardAndRailTangent = other.MaxAngleBetweenForwardAndRailTangent;
		MaxAngleBetweenUpAndRailUp = other.MaxAngleBetweenUpAndRailUp;
		MaxAngleBetweenVelocityAndRailTangent = other.MaxAngleBetweenVelocityAndRailTangent;
		MinRailLenLeftAfterEnterRail = other.MinRailLenLeftAfterEnterRail;
		MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent = other.MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent;
	}
}
