using System;
using AkiClient.Game.Aki.AI.AIMoveSplineCount;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class AiShengGuYangCamera : ISpecialGameplayCamera
{
	private ACameraActor? CameraActor;

	private TsBaseCharacter? FlyActor;

	private BaseTagComponent? TagComp;

	private BaseMoveComponent? MoveComp;

	private CharacterInputComponent? InputComp;

	private TsGameSplineActor? FlySplineActor;

	private USplineComponent? MoveSplineComp;

	private CommonEffectMoveSpline2_C? CameraMoveSplineActor;

	private UKuroMoveSplineComponent? CameraMoveSpline;

	private float SplineDistance;

	private readonly Vector InputValue = Vector.Create();

	private readonly Vector InputOffset = Vector.Create();

	private readonly Vector MaxInputOffset = Vector.Create();

	private int CurrentInputSplineIndex = 1;

	private bool IsSprint;

	private float SplineSpeed;

	private float CameraDistance;

	private float CameraMoveSpeed;

	private readonly Vector MoveSplineLocation = Vector.Create();

	private readonly Vector MoveSplineUpVector = Vector.Create();

	private readonly Vector MoveSplineRightVector = Vector.Create();

	private readonly Vector MoveSplineForwardVector = Vector.Create();

	private readonly Vector MoveTowardOffset = Vector.Create();

	private float SplineTempDistance;

	private readonly Vector JoystickOffsetLocationX = Vector.Create();

	private double JoystickPursueDistance;

	private readonly Vector CameraAimPointLocation = Vector.Create();

	private int JoystickPursueType;

	private int CameraPursueType;

	private bool IsPlayerOperation = true;

	private double LastPlayerOperationTime;

	private float PlayerCameraAngle;

	private float OperateCameraOffsetDistance;

	private float CurrentLimitPointDistance;

	private float CameraInterpDistanceY;

	private bool First = true;

	private readonly Vector TempVector1 = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	private readonly Rotator TempRotator1 = Rotator.Create();

	private readonly Rotator TempRotator2 = Rotator.Create();

	private readonly Rotator TempRotator3 = Rotator.Create();

	private readonly Transform TempTransform = Transform.Create((IQuat)(object)Quat.Create(0.0, 0.0, 0.0, 1.0), (IVector)(object)Vector.ZeroVectorProxy, (IVector)(object)Vector.OneVectorProxy);

	private UCameraComponent? Camera
	{
		get
		{
			ACameraActor? cameraActor = CameraActor;
			if (cameraActor == null || !((UnrealObject)cameraActor).IsValid())
			{
				return null;
			}
			return CameraActor.CameraComponent;
		}
	}

	public void OnInit(ACameraActor camera, CameraModelInstance cameraModel)
	{
		CameraActor = camera;
		OnInitInternal();
	}

	public void Update(float deltaTime)
	{
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_104d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_106c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Unknown result type (might be due to invalid IL or missing references)
		//IL_112d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_1147: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Unknown result type (might be due to invalid IL or missing references)
		//IL_1157: Unknown result type (might be due to invalid IL or missing references)
		//IL_115b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1160: Unknown result type (might be due to invalid IL or missing references)
		//IL_1198: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_122e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_1284: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? flyActor = FlyActor;
		if (flyActor == null || !((UnrealObject)flyActor).IsValid())
		{
			OnInitInternal();
		}
		TsBaseCharacter? flyActor2 = FlyActor;
		if (flyActor2 == null || !((UnrealObject)flyActor2).IsValid())
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !((EntityComponent)tagComp).Valid)
		{
			return;
		}
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Valid)
		{
			return;
		}
		CharacterInputComponent? inputComp = InputComp;
		if (inputComp == null || !((EntityComponent)inputComp).Valid)
		{
			return;
		}
		USplineComponent? moveSplineComp = MoveSplineComp;
		if (moveSplineComp == null || !((UnrealObject)moveSplineComp).IsValid())
		{
			return;
		}
		TsGameSplineActor? flySplineActor = FlySplineActor;
		if (flySplineActor == null || !((UnrealObject)flySplineActor).IsValid())
		{
			return;
		}
		CommonEffectMoveSpline2_C? cameraMoveSplineActor = CameraMoveSplineActor;
		if (cameraMoveSplineActor == null || !((UnrealObject)cameraMoveSplineActor).IsValid())
		{
			return;
		}
		UKuroMoveSplineComponent? cameraMoveSpline = CameraMoveSpline;
		if (cameraMoveSpline == null || !((UnrealObject)cameraMoveSpline).IsValid())
		{
			return;
		}
		ACameraActor? cameraActor = CameraActor;
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid())
		{
			return;
		}
		UCameraComponent? camera = Camera;
		if (camera == null || !((UnrealObject)camera).IsValid())
		{
			return;
		}
		IsSprint = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["怪物.AiShengGuYuan.追击玩法.冲刺"]);
		InputComp.GetMoveVector(InputValue);
		MaxInputOffset.Set(1200.0, 1200.0, 0.0);
		if (IsSprint)
		{
			Camera.SetFieldOfView(120f);
			SplineSpeed = 4500f;
			CameraMoveSpeed = ((CameraDistance >= 2300f) ? (SplineSpeed * 1.05f) : (SplineSpeed * 0.3f));
		}
		else
		{
			SplineSpeed = 2500f;
			CameraMoveSpeed = ((CameraDistance >= 2300f) ? (SplineSpeed * 1.05f) : (SplineSpeed * 0.3f));
			Camera.SetFieldOfView(105f);
		}
		if (MathUtils.Instance.IsNearlyEqual(Math.Abs(InputOffset.X), MaxInputOffset.X, (double?)0.0001))
		{
			if ((InputOffset.X > 0.0 && InputValue.X <= -0.5) || (InputOffset.X < 0.0 && InputValue.X >= 0.5))
			{
				double num = ((InputOffset.X > 0.0) ? (InputOffset.X - 70.0) : (InputOffset.X + 70.0));
				if (Math.Abs(num) < MaxInputOffset.X)
				{
					InputOffset.X = MathUtils.Instance.InterpTo(InputOffset.X, num, (double)deltaTime, 10.0);
				}
			}
		}
		else if (Math.Abs(InputOffset.X) < MaxInputOffset.X)
		{
			double num2 = ((InputValue.X >= 0.5) ? (InputOffset.X + 70.0) : (InputOffset.X - 70.0));
			if ((InputValue.X >= 0.5 || InputValue.X <= -0.5) && Math.Abs(num2) < MaxInputOffset.X)
			{
				InputOffset.X = MathUtils.Instance.InterpTo(InputOffset.X, num2, (double)deltaTime, 10.0);
			}
		}
		else
		{
			InputOffset.X = ((InputOffset.X > 0.0) ? MaxInputOffset.X : (0.0 - MaxInputOffset.X));
		}
		if (MathUtils.Instance.IsNearlyEqual(Math.Abs(InputOffset.Y), MaxInputOffset.Y, (double?)0.0001))
		{
			if ((InputOffset.Y > 0.0 && InputValue.Y <= -0.5) || (InputOffset.Y < 0.0 && InputValue.Y >= 0.5))
			{
				double num3 = ((InputOffset.Y > 0.0) ? (InputOffset.Y - 70.0) : (InputOffset.Y + 70.0));
				if (Math.Abs(num3) < MaxInputOffset.Y)
				{
					InputOffset.Y = (float)MathUtils.Instance.InterpTo(InputOffset.Y, num3, (double)deltaTime, 10.0);
				}
			}
		}
		else if (Math.Abs(InputOffset.Y) < MaxInputOffset.Y)
		{
			double num4 = ((InputValue.Y >= 0.5) ? (InputOffset.Y + 70.0) : (InputOffset.Y - 70.0));
			if ((InputValue.Y >= 0.5 || InputValue.Y <= -0.5) && Math.Abs(num4) < MaxInputOffset.Y)
			{
				InputOffset.Y = (float)MathUtils.Instance.InterpTo(InputOffset.Y, num4, (double)deltaTime, 10.0);
			}
		}
		else
		{
			InputOffset.Y = ((InputOffset.Y > 0.0) ? MaxInputOffset.Y : (0.0 - MaxInputOffset.Y));
		}
		FVector directionAtDistanceAlongSpline;
		FVectorDouble val;
		if (First)
		{
			Vector moveSplineLocation = MoveSplineLocation;
			val = MoveSplineComp.D_GetLocationAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)1);
			moveSplineLocation.FromUeVector(ref val);
			Vector moveSplineForwardVector = MoveSplineForwardVector;
			directionAtDistanceAlongSpline = MoveSplineComp.GetDirectionAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)0);
			moveSplineForwardVector.FromUeVector(ref directionAtDistanceAlongSpline);
			MoveSplineForwardVector.Multiply(200.0, MoveTowardOffset);
			MoveTowardOffset.AdditionEqual(MoveSplineLocation);
			First = false;
			Vector tempVector = TempVector1;
			val = ((AActor)FlyActor).D_K2_GetActorLocation();
			tempVector.FromUeVector(ref val);
			Vector tempVector2 = TempVector2;
			directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorForwardVector();
			tempVector2.FromUeVector(ref directionAtDistanceAlongSpline);
			TempVector2.MultiplyEqual(-1300.0);
			TempVector1.AdditionEqual(TempVector2);
			Vector tempVector3 = TempVector2;
			directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorUpVector();
			tempVector3.FromUeVector(ref directionAtDistanceAlongSpline);
			TempVector2.MultiplyEqual(250.0);
			TempVector1.AdditionEqual(TempVector2);
			((AActor)CameraActor).D_K2_SetActorLocationAndRotation(TempVector1.ToUeVector(false), ((AActor)FlyActor).K2_GetActorRotation(), false, ref WorldGlobal.SweepHitResult, false);
			Vector tempVector4 = TempVector1;
			val = ((AActor)FlyActor).D_K2_GetActorLocation();
			tempVector4.FromUeVector(ref val);
			Vector tempVector5 = TempVector2;
			directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorForwardVector();
			tempVector5.FromUeVector(ref directionAtDistanceAlongSpline);
			TempVector2.MultiplyEqual(-1100.0);
			TempVector1.AdditionEqual(TempVector2);
			Vector tempVector6 = TempVector2;
			directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorUpVector();
			tempVector6.FromUeVector(ref directionAtDistanceAlongSpline);
			TempVector2.MultiplyEqual(150.0);
			TempVector1.AdditionEqual(TempVector2);
			((AActor)CameraMoveSplineActor).D_K2_SetActorLocationAndRotation(TempVector1.ToUeVector(false), ((AActor)FlyActor).K2_GetActorRotation(), false, ref WorldGlobal.SweepHitResult, false);
		}
		SplineTempDistance = SplineDistance + SplineSpeed * deltaTime;
		Vector moveSplineLocation2 = MoveSplineLocation;
		val = MoveSplineComp.D_GetLocationAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)1);
		moveSplineLocation2.FromUeVector(ref val);
		Vector moveSplineUpVector = MoveSplineUpVector;
		directionAtDistanceAlongSpline = MoveSplineComp.GetUpVectorAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)0);
		moveSplineUpVector.FromUeVector(ref directionAtDistanceAlongSpline);
		Vector moveSplineRightVector = MoveSplineRightVector;
		directionAtDistanceAlongSpline = MoveSplineComp.GetRightVectorAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)0);
		moveSplineRightVector.FromUeVector(ref directionAtDistanceAlongSpline);
		Vector moveSplineForwardVector2 = MoveSplineForwardVector;
		directionAtDistanceAlongSpline = MoveSplineComp.GetDirectionAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)0);
		moveSplineForwardVector2.FromUeVector(ref directionAtDistanceAlongSpline);
		MoveSplineForwardVector.Multiply(200.0, MoveTowardOffset);
		MoveTowardOffset.AdditionEqual(MoveSplineLocation);
		MoveSplineUpVector.Multiply(InputOffset.X, TempVector1);
		MoveSplineRightVector.Multiply(InputOffset.Y, TempVector2);
		TempVector1.Addition(TempVector2, JoystickOffsetLocationX);
		Vector tempVector7 = TempVector1;
		val = ((AActor)FlyActor).D_K2_GetActorLocation();
		tempVector7.FromUeVector(ref val);
		Vector tempVector8 = TempVector2;
		val = ((AActor)CameraActor).D_K2_GetActorLocation();
		tempVector8.FromUeVector(ref val);
		CameraDistance = (float)Vector.Dist(TempVector1, TempVector2);
		MoveTowardOffset.Addition(JoystickOffsetLocationX, TempVector2);
		JoystickPursueDistance = Vector.Dist(TempVector1, TempVector2);
		MoveSplineUpVector.Multiply(MathUtils.Instance.RangeClamp(InputOffset.X, -1200.0, 1200.0, -600.0, 600.0), TempVector1);
		MoveSplineRightVector.Multiply(MathUtils.Instance.RangeClamp(InputOffset.Y, -1200.0, 1200.0, -600.0, 600.0), TempVector2);
		TempVector1.AdditionEqual(TempVector2);
		Vector tempVector9 = TempVector2;
		val = MoveSplineComp.D_GetLocationAtDistanceAlongSpline(SplineTempDistance + 2000f, (ESplineCoordinateSpace)1);
		tempVector9.FromUeVector(ref val);
		TempVector1.Addition(TempVector2, CameraAimPointLocation);
		if (SplineTempDistance >= CurrentLimitPointDistance)
		{
			CurrentInputSplineIndex++;
			CurrentLimitPointDistance = MoveSplineComp.GetDistanceAlongSplineAtSplinePoint(CurrentInputSplineIndex);
		}
		if (!IsSprint)
		{
			double num5 = ((JoystickPursueType == 1) ? 100.0 : 200.0);
			double num6 = ((JoystickPursueType == 3) ? 300.0 : 400.0);
			if (JoystickPursueDistance < num5)
			{
				JoystickPursueType = 1;
			}
			else if (JoystickPursueDistance < num6)
			{
				JoystickPursueType = 2;
			}
			else
			{
				JoystickPursueType = 3;
			}
			switch (CameraPursueType)
			{
			case 0:
				if (CameraDistance <= 1000f)
				{
					CameraPursueType = 1;
					CameraMoveSpeed = SplineSpeed * 0.85f;
				}
				else if (CameraDistance < 1500f)
				{
					CameraPursueType = 2;
					CameraMoveSpeed = SplineSpeed - 10f;
				}
				else
				{
					CameraPursueType = 3;
					CameraMoveSpeed = SplineSpeed * 1.1f;
				}
				break;
			case 1:
				if (CameraDistance >= 1100f)
				{
					CameraPursueType = 2;
					CameraMoveSpeed = SplineSpeed - 100f;
				}
				break;
			case 2:
				if (CameraDistance <= 900f)
				{
					CameraPursueType = 1;
					CameraMoveSpeed = SplineSpeed * 0.85f;
				}
				else if (CameraDistance >= 1500f)
				{
					CameraPursueType = 3;
					CameraMoveSpeed = SplineSpeed * 1.2f;
				}
				break;
			case 3:
				if (CameraDistance <= 1300f)
				{
					CameraPursueType = 2;
					CameraMoveSpeed = SplineSpeed - 1f;
				}
				break;
			}
		}
		if (MathUtils.Instance.IsNearlyZero(InputValue.Y, (double?)null))
		{
			if (IsPlayerOperation && Time.Instance.Now - LastPlayerOperationTime > 1000.0)
			{
				IsPlayerOperation = false;
			}
			else
			{
				Vector tempVector10 = TempVector1;
				directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorForwardVector();
				tempVector10.FromUeVector(ref directionAtDistanceAlongSpline);
				TempVector1.Z = 0.0;
				TempVector1.Normalize(9.999999747378752E-05);
				Vector tempVector11 = TempVector2;
				directionAtDistanceAlongSpline = MoveSplineComp.GetDirectionAtDistanceAlongSpline(SplineTempDistance + 1000f, (ESplineCoordinateSpace)0);
				tempVector11.FromUeVector(ref directionAtDistanceAlongSpline);
				TempVector2.Z = 0.0;
				TempVector2.Normalize(9.999999747378752E-05);
				double num7 = Math.Acos(MathUtils.Instance.Clamp(TempVector1.DotProduct(TempVector2), -1.0, 1.0)) * 57.295780181884766;
				num7 = MathUtils.Instance.Clamp(num7, -25.0, 25.0);
				PlayerCameraAngle = (float)(AtOriginLeft(Vector.ZeroVectorProxy, TempVector2, TempVector1) ? (0.0 - num7) : num7);
				double num8 = MathUtils.Instance.RangeClamp(PlayerCameraAngle, -25f, 25f, 0f, 790f);
				OperateCameraOffsetDistance = (float)MathUtils.Instance.InterpTo((double)OperateCameraOffsetDistance, num8, (double)deltaTime, 5.0);
			}
		}
		else
		{
			Vector tempVector12 = TempVector1;
			val = ((AActor)CameraActor).D_K2_GetActorLocation();
			tempVector12.FromUeVector(ref val);
			Vector tempVector13 = TempVector2;
			val = ((AActor)FlyActor).D_K2_GetActorLocation();
			tempVector13.FromUeVector(ref val);
			TempVector2.SubtractionEqual(TempVector1);
			TempVector2.Normalize(9.999999747378752E-05);
			TempVector2.Z = 0.0;
			TempVector2.Normalize(9.999999747378752E-05);
			CameraAimPointLocation.Subtraction(TempVector1, TempVector3);
			TempVector3.Normalize(9.999999747378752E-05);
			TempVector3.Z = 0.0;
			TempVector3.Normalize(9.999999747378752E-05);
			double num9 = Math.Acos(MathUtils.Instance.Clamp(TempVector2.DotProduct(TempVector3), -1.0, 1.0)) * 57.295780181884766;
			num9 = MathUtils.Instance.Clamp(num9, -25.0, 25.0);
			PlayerCameraAngle = (float)(AtOriginLeft(Vector.ZeroVectorProxy, TempVector2, TempVector3) ? (0.0 - num9) : num9);
			IsPlayerOperation = true;
			LastPlayerOperationTime = Time.Instance.Now;
			double num10 = MathUtils.Instance.RangeClamp(PlayerCameraAngle, -25f, 25f, 0f, 790f);
			OperateCameraOffsetDistance = (float)MathUtils.Instance.InterpTo((double)OperateCameraOffsetDistance, num10, (double)deltaTime, 3.0);
		}
		Vector tempVector14 = TempVector1;
		val = ((AActor)FlyActor).D_K2_GetActorLocation();
		tempVector14.FromUeVector(ref val);
		Vector tempVector15 = TempVector2;
		directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorForwardVector();
		tempVector15.FromUeVector(ref directionAtDistanceAlongSpline);
		TempVector2.MultiplyEqual(-1100.0);
		TempVector1.AdditionEqual(TempVector2);
		Vector tempVector16 = TempVector2;
		directionAtDistanceAlongSpline = ((AActor)FlyActor).GetActorUpVector();
		tempVector16.FromUeVector(ref directionAtDistanceAlongSpline);
		TempVector2.MultiplyEqual(250.0);
		TempVector1.AdditionEqual(TempVector2);
		Vector tempVector17 = TempVector2;
		val = ((AActor)CameraMoveSplineActor).D_K2_GetActorLocation();
		tempVector17.FromUeVector(ref val);
		MathUtils.Instance.VectorInterpTo(TempVector2, TempVector1, (double)deltaTime, (double)CameraMoveSpeed, TempVector3);
		Rotator tempRotator = TempRotator1;
		FRotator val2 = ((AActor)CameraMoveSplineActor).K2_GetActorRotation();
		tempRotator.FromUeRotator(ref val2);
		Rotator tempRotator2 = TempRotator2;
		val = ((AActor)CameraMoveSplineActor).D_K2_GetActorLocation();
		FVectorDouble val3 = CameraAimPointLocation.ToUeVector(false);
		val2 = UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val3);
		tempRotator2.FromUeRotator(ref val2);
		MathUtils.Instance.RotatorInterpConstantTo(TempRotator1, TempRotator2, deltaTime, 60f, TempRotator3);
		((AActor)CameraMoveSplineActor).D_K2_SetActorLocationAndRotation(TempVector3.ToUeVector(false), TempRotator3.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		Rotator tempRotator3 = TempRotator1;
		val2 = ((AActor)CameraActor).K2_GetActorRotation();
		tempRotator3.FromUeRotator(ref val2);
		MathUtils.Instance.RotatorInterpConstantTo(TempRotator1, TempRotator2, deltaTime, 60f, TempRotator3);
		CameraInterpDistanceY = (float)MathUtils.Instance.InterpTo((double)CameraInterpDistanceY, (double)OperateCameraOffsetDistance, (double)deltaTime, 6.0);
		((AActor)CameraActor).D_K2_SetActorLocationAndRotation(((USplineComponent)CameraMoveSpline).D_GetLocationAtDistanceAlongSpline(CameraInterpDistanceY, (ESplineCoordinateSpace)1), TempRotator3.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		TempRotator1.Set(0f, 0f, MoveSplineComp.GetRollAtDistanceAlongSpline(SplineTempDistance, (ESplineCoordinateSpace)0) * 0.9f);
		((USceneComponent)Camera).K2_SetRelativeRotation(TempRotator1.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		SplineDistance = SplineTempDistance;
	}

	public void OnDestroy()
	{
		if (FlySplineActor != null)
		{
			ActorSystem.Instance.Put("AiShengGuYangCamera.OnDestroy1", (AActor)(object)FlySplineActor, (TClearFunction)null);
			MoveSplineComp = null;
			FlySplineActor = null;
		}
		if (CameraMoveSplineActor != null)
		{
			ActorSystem.Instance.Put("AiShengGuYangCamera.OnDestroy2", (AActor)(object)CameraMoveSplineActor, (TClearFunction)null);
			CameraMoveSpline = null;
			CameraMoveSplineActor = null;
		}
		CameraActor = null;
		FlyActor = null;
		TagComp = null;
		MoveComp = null;
		InputComp = null;
	}

	private void OnInitInternal()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		TsBaseCharacter tsBaseCharacter = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
		if (tsBaseCharacter == null)
		{
			return;
		}
		FlyActor = tsBaseCharacter;
		tsBaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)5,
			CustomMode = 0,
			Context = "[AiShengGuYangCamera.OnInitInternal]"
		});
		WorldEntity? entity2 = getCurrentEntity.Entity;
		MoveComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseMoveComponent>() : null);
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			MoveComp.CanMoveFromInput = false;
		}
		WorldEntity? entity3 = getCurrentEntity.Entity;
		TagComp = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseTagComponent>() : null);
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !((EntityComponent)tagComp).Valid)
		{
			return;
		}
		WorldEntity? entity4 = getCurrentEntity.Entity;
		InputComp = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterInputComponent>() : null);
		CharacterInputComponent? inputComp = InputComp;
		if (inputComp == null || !((EntityComponent)inputComp).Valid)
		{
			return;
		}
		TempTransform.Set((IVector)(object)Vector.ZeroVectorProxy, (IQuat)(object)Quat.Create(0.0, 0.0, 0.0, 1.0), (IVector)(object)Vector.OneVectorProxy);
		CommonEffectMoveSpline2_C? cameraMoveSplineActor = CameraMoveSplineActor;
		if (cameraMoveSplineActor == null || !((UnrealObject)cameraMoveSplineActor).IsValid())
		{
			CameraMoveSplineActor = ActorSystem.Instance.Get(CommonEffectMoveSpline2_C.StaticClass(), TempTransform.ToUeTransform(), (AActor)null, true) as CommonEffectMoveSpline2_C;
			CameraMoveSpline = CameraMoveSplineActor?.KuroMoveSpline;
		}
		TsGameSplineActor? flySplineActor = FlySplineActor;
		if (flySplineActor == null || !((UnrealObject)flySplineActor).IsValid())
		{
			FlySplineActor = ActorSystem.Instance.Get(TsGameSplineActor.StaticClass(), TempTransform.ToUeTransform(), (AActor)null, true) as TsGameSplineActor;
		}
		USplineComponent? moveSplineComp = MoveSplineComp;
		if (moveSplineComp == null || !((UnrealObject)moveSplineComp).IsValid())
		{
			TsGameSplineActor? flySplineActor2 = FlySplineActor;
			if (flySplineActor2 != null && ((UnrealObject)flySplineActor2).IsValid())
			{
				MoveSplineComp = GameSplineUtils.InitGameSplineBySplineEntity(118003752, FlySplineActor);
			}
		}
	}

	private bool AtOriginLeft(Vector origin, Vector target, Vector originDirection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = origin.ToUeVector(false);
		FVectorDouble val2 = originDirection.ToUeVector(false);
		Vector val3 = Vector.Create((IVector)(object)UKismetMathLibrary.GetRightVector(UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val2)));
		Vector val4 = Vector.Create();
		target.Subtraction(origin, val4);
		val4.Normalize(9.99999993922529E-09);
		return Math.Acos(MathUtils.Instance.Clamp(val3.DotProduct(val4), -1.0, 1.0)) * 57.295780181884766 > 90.0;
	}
}
