using UnrealEngine;

namespace CSharpScript.Core.Model;

public struct FAiSenseObject
{
	public int AiSenseId;

	public FVector2D AiSenseHorizontalAngle;

	public FVector2D AiSenseVerticalAngle;

	public bool AiSenseCantBeBlock;

	public int AiSenseBlockType;

	public bool WithAngleHorizontal;

	public bool WithAngleVertical;

	public float SenseDistanceRangeMin;

	public float SenseDistanceRangeMax;

	public float SquaredWalkSenseRate;

	public float SquaredAirSenseRate;
}
