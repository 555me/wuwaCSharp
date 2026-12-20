using UnrealEngine;

public sealed class TargetMipRequestView
{
	public required UCameraComponent Camera;

	public required FVector Root;

	public required FRotator Rotation;

	public required FVector ArmOffset;

	public required FRotator ArmRotation;

	public float ArmLength;

	public float FieldOfView;

	public bool DisplayStateVerified;
}
