using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkWeaponModelHandle
{
	private AActor? Actor;

	private float DeltaSecondRotate;

	private bool IsRotating;

	private Rotator? Rotator;

	private ERotateAxis? RotateAxis;

	private bool IsRotatePlus;

	public DreamLinkWeaponModelHandle(AActor Actor)
	{
		this.Actor = Actor;
		Rotator = Rotator.Create();
	}

	public void SetRotateParam(float aroundTime, ERotateAxis axis = ERotateAxis.Yaw, bool isPlus = true)
	{
		DeltaSecondRotate = ((aroundTime != 0f) ? (360f / aroundTime) : 0f);
		RotateAxis = axis;
		IsRotatePlus = isPlus;
	}

	public void StartRotate()
	{
		IsRotating = true;
	}

	public void StopRotate()
	{
		IsRotating = false;
	}

	public void Tick(float deltaTime)
	{
		OnRotate(deltaTime);
	}

	protected void OnRotate(float deltaTime)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (IsRotating && !(DeltaSecondRotate <= 0f) && Actor != null)
		{
			int num = (IsRotatePlus ? 1 : (-1));
			float num2 = DeltaSecondRotate * deltaTime * (float)num;
			if (RotateAxis == ERotateAxis.Pitch)
			{
				Rotator.Pitch = num2;
			}
			else if (RotateAxis == ERotateAxis.Yaw)
			{
				Rotator.Yaw = num2;
			}
			else if (RotateAxis == ERotateAxis.Roll)
			{
				Rotator.Roll = num2;
			}
			FHitResult val = new FHitResult();
			Actor.K2_AddActorLocalRotation(Rotator.ToUeRotator(), false, ref val, false);
		}
	}

	public void Destroy()
	{
		Actor = null;
	}
}
