namespace CSharpScript.Game.Module.VehicleStream;

public enum ERunningSubState
{
	None,
	Normal,
	BrakingByObstruction,
	BrakingByIntersection,
	WaitingModelBuffer,
	SlowDownByTurn,
	SlowDownByUphillSlope,
	SlowDownByDownhillSlope
}
