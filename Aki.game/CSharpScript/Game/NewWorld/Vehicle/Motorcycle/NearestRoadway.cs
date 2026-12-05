using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class NearestRoadway : IClear
{
	public Vector NearestPos = Vector.Create();

	public UKuroRoadway? Roadway;

	public bool ClearObject()
	{
		NearestPos.Reset();
		Roadway = null;
		return true;
	}
}
