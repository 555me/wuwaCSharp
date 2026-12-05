using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SundialControl;

public class RotatingRing
{
	public AActor RingActor;

	public double SimpleRotateAngle;

	public int TotalSocket;

	public int CurSocket;

	public bool IsShine;

	public float InitYaw;

	public float RotateSpeed;

	public RotatingRing(AActor ringActor, float simpleRotateAngle, float rotateSpeed)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		RingActor = ringActor;
		SimpleRotateAngle = simpleRotateAngle;
		TotalSocket = (int)(360f / simpleRotateAngle);
		CurSocket = 0;
		IsShine = false;
		RotateSpeed = rotateSpeed;
		FRotator relativeRotation = RingActor.RootComponent.RelativeRotation;
		InitYaw = relativeRotation.Yaw;
	}
}
