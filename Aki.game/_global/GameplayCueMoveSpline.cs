using System;
using AkiClient.Game.Aki.AI.AIMoveSplineCount;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueMoveSpline : GameplayCueEffect
{
	private const float WIDTH = 70f;

	private const float LENGTH = 100f;

	private const float TANGENT = 130f;

	private const float SPLINE_MOVE_SPEED = 520f;

	private const float SPLINE_ROTATION_SPEED = 20f;

	private UKuroMoveSplineComponent? KuroMoveSplineInternal;

	private float SplinePosition;

	private float SplineRotationSpeedAccumulation;

	private bool IsBackward;

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(EffectViewHandle);
			if (sureEffectActor != null)
			{
				MoveSplineAI_C.元素球跟随(delta, sureEffectActor, ActorInternal as TsBaseCharacter, KuroMoveSplineInternal, SplinePosition, 520f, 20f, SplineRotationSpeedAccumulation, IsBackward, null, ref SplinePosition, ref SplineRotationSpeedAccumulation, ref IsBackward);
			}
		}
	}

	protected override void OnDestroy()
	{
		ActorSystem.Instance.Put("GameplayCueMoveSpline.OnDestroy", ((UActorComponent)KuroMoveSplineInternal).GetOwner(), (TClearFunction)null);
		base.OnDestroy();
	}

	protected override void AttachEffect(bool _ = false)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		_003C_003Ey__InlineArray4<FVector> buffer = default;
		buffer[0] = new FVector(-70f, 0f, 0f);
		buffer[1] = new FVector(0f, 100f, 0f);
		buffer[2] = new FVector(70f, 0f, 0f);
		buffer[3] = new FVector(0f, -100f, 0f);
		Span<FVector> span = buffer;
		_003C_003Ey__InlineArray4<FVector> buffer2 = default;
		buffer2[0] = new FVector(0f, 130f, 0f);
		buffer2[1] = new FVector(130f, 0f, 0f);
		buffer2[2] = new FVector(0f, -130f, 0f);
		buffer2[3] = new FVector(-130f, 0f, 0f);
		Span<FVector> span2 = buffer2;
		KuroMoveSplineInternal = SpawnKuroMoveSpline();
		((USplineComponent)KuroMoveSplineInternal).SetClosedLoop(true, true);
		((USplineComponent)KuroMoveSplineInternal).ClearSplinePoints(true);
		TArray<FSplinePoint> val = new TArray<FSplinePoint>();
		for (int i = 0; i < span.Length; i++)
		{
			FSplinePoint val2 = new FSplinePoint
			{
				InputKey = i,
				Position = span[i],
				ArriveTangent = span2[i],
				LeaveTangent = span2[i],
				Scale = Vector.OneVector,
				Type = TEnumAsByte<ESplinePointType>.op_Implicit((ESplinePointType)4)
			};
			val.Add(val2);
		}
		((USplineComponent)KuroMoveSplineInternal).AddPoints(ref val, true);
	}

	private UKuroMoveSplineComponent SpawnKuroMoveSpline()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), ((AActor)ActorInternal).D_GetTransform(), (AActor)null, true);
		TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(UKuroMoveSplineComponent.StaticClass());
		FTransformDouble val3 = ((AActor)ActorInternal).D_GetTransform();
		UActorComponent val4 = val.D_AddComponentByClass(val2, false, ref val3, false, default(FName));
		return (UKuroMoveSplineComponent)(object)((val4 is UKuroMoveSplineComponent) ? val4 : null);
	}
}
