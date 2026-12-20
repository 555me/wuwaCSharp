using UnrealEngine;

internal class BudClimbingCorrectParams
{
	public readonly Vector DeltaPos = Vector.Create();

	public FQuat DeltaRotation;

	public FQuat AppliedRotation;

	public float BeginTime;

	public float TotalDuration;

	public UAnimSequenceBase Animation;

	public bool EnableDebugLog;

	public FVectorDouble TargetPosition;

	public FQuat TargetRotation;

	public double AppliedX;

	public double AppliedY;

	public double AppliedZ;

	public readonly BudClimbingCorrectChannel ChX = new BudClimbingCorrectChannel();

	public readonly BudClimbingCorrectChannel ChY = new BudClimbingCorrectChannel();

	public readonly BudClimbingCorrectChannel ChZ = new BudClimbingCorrectChannel();

	public readonly BudClimbingCorrectChannel ChLook = new BudClimbingCorrectChannel();
}
