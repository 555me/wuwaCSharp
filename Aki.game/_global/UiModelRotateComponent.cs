using UnrealEngine;

public class UiModelRotateComponent : UiModelComponentBase
{
	private UiModelActorComponent? ActorComponent;

	private float DeltaSecondRotate;

	private bool IsRotating;

	private Rotator? Rotator;

	private ERotateAxis? RotateAxis;

	private bool IsRotatePlus;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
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
		NeedTick = true;
	}

	public void StopRotate()
	{
		IsRotating = false;
		NeedTick = false;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (IsRotating && !(DeltaSecondRotate <= 0f))
		{
			int num = (IsRotatePlus ? 1 : (-1));
			float num2 = DeltaSecondRotate * deltaTime * 1000f * (float)num;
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
			ActorComponent.Actor.K2_AddActorLocalRotation(Rotator.ToUeRotator(), false, ref val, false);
		}
	}
}
