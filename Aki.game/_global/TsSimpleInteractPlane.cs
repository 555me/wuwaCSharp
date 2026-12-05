using System;
using AkiClient.Game.Aki.Core.World;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPlane.TsSimpleInteractPlane_C")]
public class TsSimpleInteractPlane : TsSimpleInteractBase, IUnrealUObject, IUnrealObject
{
	private static readonly FLinearColor RedColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor YellowColor = new FLinearColor(1f, 1f, 0f, 1f);

	private static readonly FLinearColor GreenColor = new FLinearColor(0f, 1f, 0f, 1f);

	private const float DRAW_TIME = 0.05f;

	private const float DEFAULT_THICKNESS = 4f;

	private const float DEFAULT_ARROW_SIZE = 100f;

	private const float DRAW_LENGTH = 200f;

	[StaticVariableRuleIgnore]
	private static readonly Vector ForwardOffset = Vector.Create(200.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	private static readonly FVector[] DrawPoints = new FVector[4]
	{
		new FVector(0f, -1f, -1f),
		new FVector(0f, -1f, 1f),
		new FVector(0f, 1f, -1f),
		new FVector(0f, 1f, 1f)
	};

	private static readonly FColor TextColor = new FColor(byte.MaxValue, (byte)128, (byte)128, byte.MaxValue);

	private const float TEXT_SIZE = 200f;

	private const float LEGAL_CHECK_PERIOD = 100f;

	private const float SMALL_VALUE = 0.1f;

	private const string PROFILE_KEY_CEHCK_LEGAL = "TsSimpleInteractPlane_CheckLegal";

	private const string PROFILE_KEY = "TsSimpleInteractPlane_GetBestTransform";

	private Vector? SelfForward;

	private Vector? SelfBackward;

	private Vector? SelfRight;

	private Vector? SelfUp;

	private readonly bool IsHorizontalPlane;

	private Vector? TmpResultLocation;

	private Rotator? TmpResultRotator;

	private float ForwardSizeSquared2D;

	private Vector? Forward2D;

	private Rotator? NormalRotator;

	private Vector? TmpLocation;

	private Vector? StartLocation;

	private Vector? EndLocation;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPlane.TsSimpleInteractPlane_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PlaneHalfHeight;

	private static int __PropertyOffset_PlaneHalfWidth;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float PlaneHalfHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneHalfHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneHalfHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float PlaneHalfWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneHalfWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneHalfWidth) = value;
		}
	}

	protected override void OnBeginPlay()
	{
		SelfForward = Vector.Create();
		SelfRight = Vector.Create();
		SelfUp = Vector.Create();
		SelfBackward = Vector.Create();
		Forward2D = Vector.Create();
		TmpResultLocation = Vector.Create();
		TmpResultRotator = Rotator.Create();
		TmpLocation = Vector.Create();
		StartLocation = Vector.Create();
		EndLocation = Vector.Create();
		NormalRotator = Rotator.Create();
		base.OnBeginPlay();
	}

	protected override void UpdateData()
	{
		base.UpdateData();
		Quat rotation = SelfTransform.GetRotation();
		rotation.RotateVector(Vector.ForwardVectorProxy, SelfForward);
		rotation.RotateVector(Vector.RightVectorProxy, SelfRight);
		SelfForward.CrossProduct(SelfRight, SelfUp);
		ForwardSizeSquared2D = (float)(1.0 - MathUtils.Instance.Square(SelfForward.Z));
		if (!IsHorizontalPlane)
		{
			Forward2D.DeepCopy(SelfForward);
			Forward2D.Z = 0.0;
			Forward2D.DivisionEqual((double)ForwardSizeSquared2D);
			MathUtils.Instance.LookRotationForwardFirst(SelfBackward, Vector.UpVectorProxy, (object)NormalRotator);
		}
	}

	protected override bool CheckLegal()
	{
		if (TmpLocation == null)
		{
			TmpLocation = Vector.Create();
		}
		if (StartLocation == null)
		{
			StartLocation = Vector.Create();
		}
		if (EndLocation == null)
		{
			EndLocation = Vector.Create();
		}
		_ = IsLegal;
		if (LineTrace == null)
		{
			InitTraceInfo();
		}
		int num = (int)Math.Ceiling(PlaneHalfHeight * 2f / 100f) + 1;
		float num2 = ((num > 1) ? (PlaneHalfHeight * 2f / (float)(num - 1)) : 0f);
		float num3 = 0f - PlaneHalfHeight;
		for (int i = 0; i < num; i++)
		{
			TmpLocation.X = 0.0;
			TmpLocation.Y = 0f - PlaneHalfWidth;
			TmpLocation.Z = num3;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			TmpLocation.Y = PlaneHalfWidth;
			SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
			((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)this;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)StartLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)EndLocation);
			if (TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractPlane_CheckLegal"))
			{
				return false;
			}
			num3 += num2;
		}
		int num4 = (int)Math.Ceiling(PlaneHalfWidth * 2f / 100f) + 1;
		float num5 = ((num4 > 1) ? (PlaneHalfWidth * 2f / (float)(num4 - 1)) : 0f);
		float num6 = 0f - PlaneHalfWidth;
		for (int j = 0; j < num4; j++)
		{
			TmpLocation.X = 0.0;
			TmpLocation.Y = num6;
			TmpLocation.Z = 0f - PlaneHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			TmpLocation.Z = PlaneHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
			((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)this;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)StartLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)EndLocation);
			if (TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractPlane_CheckLegal"))
			{
				return false;
			}
			num6 += num5;
		}
		return true;
	}

	protected override void OnDraw()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		FLinearColor val = (IsLegal ? GreenColor : YellowColor);
		TmpLocation.X = 0.0;
		int num = DrawPoints.Length;
		for (int i = 0; i < num; i++)
		{
			TmpLocation.Y = DrawPoints[i].Y * PlaneHalfWidth;
			TmpLocation.Z = DrawPoints[i].Z * PlaneHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			for (int j = i + 1; j < num; j++)
			{
				TmpLocation.Y = DrawPoints[j].Y * PlaneHalfWidth;
				TmpLocation.Z = DrawPoints[j].Z * PlaneHalfHeight;
				SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, StartLocation.ToUeVector(false), EndLocation.ToUeVector(false), val, 0.05f, 4f);
			}
		}
		SelfTransform.TransformPositionNoScale(ForwardOffset, EndLocation);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, ((AActor)this).D_K2_GetActorLocation(), EndLocation.ToUeVector(false), 100f, RedColor, 0.05f, 4f);
	}

	protected override void SetText(FVector offset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Text.HorizontalAlignment = TEnumAsByte<EHorizTextAligment>.op_Implicit((EHorizTextAligment)1);
		Text.SetWorldSize(200f);
		Text.SetTextRenderColor(TextColor);
		Text.Text = FText.op_Implicit($"Plane {TypeId}");
	}

	protected override SSimpleInteractResult OnGetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		UpdateData();
		SSimpleInteractResult tmpResult = TmpResult;
		Vector? actorLocation = ActorLocation;
		FVectorDouble val = actor.D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		ActorLocation.Subtraction(SelfLocation, SelfToActor);
		tmpResult.Success = SelfToActor.DotProduct(SelfForward) > (double)radius;
		if (!tmpResult.Success)
		{
			return tmpResult;
		}
		MoveOffset.FromUeVector(ref moveOffset);
		if (IsHorizontalPlane)
		{
			(Vector, Rotator, float) bestTransformHorizontal = GetBestTransformHorizontal(halfHeight, radius);
			tmpResult.Location = bestTransformHorizontal.Item1.ToUeVectorOld();
			tmpResult.Rotator = bestTransformHorizontal.Item2.ToUeRotator();
			tmpResult.SquaredOffsetLength = bestTransformHorizontal.Item3;
		}
		else
		{
			(Vector, Rotator, float) bestTransformNotHorizontal = GetBestTransformNotHorizontal(halfHeight, radius);
			tmpResult.Location = bestTransformNotHorizontal.Item1.ToUeVectorOld();
			tmpResult.Rotator = bestTransformNotHorizontal.Item2.ToUeRotator();
			tmpResult.SquaredOffsetLength = bestTransformNotHorizontal.Item3;
		}
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)actor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)ActorLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)tmpResult.Location);
		tmpResult.Success = !TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractPlane_GetBestTransform");
		return tmpResult;
	}

	private (Vector, Rotator, float) GetBestTransformHorizontal(float halfHeight, float radius)
	{
		double num = SelfRight.DotProduct(SelfToActor);
		double num2 = SelfUp.DotProduct(SelfToActor);
		double num3 = num + SelfRight.DotProduct(MoveOffset);
		double num4 = num2 + SelfUp.DotProduct(MoveOffset);
		double num5 = Math.Abs(num3);
		double num6 = Math.Abs(num4);
		float planeHalfWidth = PlaneHalfWidth;
		float planeHalfHeight = PlaneHalfHeight;
		if (num5 < (double)planeHalfWidth && num6 < (double)planeHalfHeight)
		{
			ActorLocation.Addition(MoveOffset, TmpResultLocation);
			double num7 = SelfLocation.Z + SelfForward.X * (double)radius;
			double num8 = num7 - TmpResultLocation.Z;
			TmpResultLocation.Z = num7;
			MathUtils.Instance.LookRotationForwardFirst(SelfBackward, MoveOffset, (object)TmpResultRotator);
			return (TmpResultLocation, TmpResultRotator, (float)(num8 * num8));
		}
		double num9 = Math.Abs(num);
		double num10 = Math.Abs(num2);
		double num11 = MathUtils.Instance.Square(num9 + (double)planeHalfWidth) + MathUtils.Instance.Square(num10 + (double)planeHalfHeight);
		double num12 = MoveOffset.SizeSquared2D();
		if (num11 <= num12)
		{
			TmpResultLocation.X = radius;
			TmpResultLocation.Y = ((num3 > 0.0) ? (0f - planeHalfWidth) : planeHalfWidth);
			TmpResultLocation.Z = ((num4 > 0.0) ? (0f - planeHalfHeight) : planeHalfHeight);
			SelfTransform.TransformPositionNoScale(TmpResultLocation, TmpResultLocation);
			TmpResultLocation.Subtraction(ActorLocation, TmpVector1);
			MathUtils.Instance.LookRotationForwardFirst(SelfBackward, TmpVector1, (object)TmpResultRotator);
			double num13 = MathUtils.Instance.Square(TmpResultLocation.Z - (ActorLocation.Z + MoveOffset.Z)) + MathUtils.Instance.Square((double)((float)Math.Sqrt(num12) - (float)Math.Sqrt(num11)));
			return (TmpResultLocation, TmpResultRotator, (float)num13);
		}
		if (FindHitMatrixAndCircle(planeHalfWidth, planeHalfHeight, num, num2, num12, num3, num4))
		{
			TmpResultLocation.X = radius;
			TmpResultLocation.Subtraction(ActorLocation, TmpVector1);
			MathUtils.Instance.LookRotationForwardFirst(SelfBackward, TmpVector1, (object)TmpResultRotator);
			double num14 = MathUtils.Instance.Square(TmpResultLocation.Z - (ActorLocation.Z + MoveOffset.Z));
			return (TmpResultLocation, TmpResultRotator, (float)num14);
		}
		TmpResultLocation.X = radius;
		TmpResultLocation.Y = ((num3 > 0.0) ? planeHalfWidth : (0f - planeHalfWidth));
		TmpResultLocation.Z = ((num4 > 0.0) ? planeHalfHeight : (0f - planeHalfHeight));
		SelfTransform.TransformPositionNoScale(TmpResultLocation, TmpResultLocation);
		TmpResultLocation.Subtraction(ActorLocation, TmpVector1);
		MathUtils.Instance.LookRotationForwardFirst(SelfBackward, TmpVector1, (object)TmpResultRotator);
		num11 = MathUtils.Instance.Square(num9 - (double)planeHalfWidth) + MathUtils.Instance.Square(num10 - (double)planeHalfHeight);
		double num15 = MathUtils.Instance.Square(TmpResultLocation.Z - (ActorLocation.Z + MoveOffset.Z)) + num12 + num11 - (double)(2f * (float)Math.Sqrt(num12 * num11));
		return (TmpResultLocation, TmpResultRotator, (float)num15);
	}

	private bool FindHitMatrixAndCircle(double validHalfWidth, double validHalfHeight, double yActor, double zActor, double moveOffsetSizeSquared2D, double yMoveTarget, double zMoveTarget)
	{
		double num = moveOffsetSizeSquared2D * 10.0;
		for (int i = 0; i < 2; i++)
		{
			double num2 = ((i == 0) ? validHalfWidth : (0.0 - validHalfWidth));
			double num3 = moveOffsetSizeSquared2D - MathUtils.Instance.Square(yActor - num2);
			if (!(num3 > 0.0))
			{
				continue;
			}
			double num4 = Math.Sqrt(num3);
			double num5 = zActor - num4;
			if (Math.Abs(num5) < validHalfHeight)
			{
				double num6 = MathUtils.Instance.Square(num2 - yMoveTarget) + MathUtils.Instance.Square(num5 - zMoveTarget);
				if (num6 < num)
				{
					num = num6;
					TmpResultLocation.Y = num2;
					TmpResultLocation.Z = num5;
				}
			}
			num5 = zActor + num4;
			if (Math.Abs(num5) < validHalfHeight)
			{
				double num7 = MathUtils.Instance.Square(num2 - yMoveTarget) + MathUtils.Instance.Square(num5 - zMoveTarget);
				if (num7 < num)
				{
					num = num7;
					TmpResultLocation.Y = num2;
					TmpResultLocation.Z = num5;
				}
			}
		}
		for (int j = 0; j < 2; j++)
		{
			double num8 = ((j == 0) ? validHalfHeight : (0.0 - validHalfHeight));
			double num9 = moveOffsetSizeSquared2D - MathUtils.Instance.Square(zActor - num8);
			if (!(num9 > 0.0))
			{
				continue;
			}
			float num10 = (float)Math.Sqrt(num9);
			double num11 = yActor - (double)num10;
			if (Math.Abs(yActor) < validHalfWidth)
			{
				double num12 = MathUtils.Instance.Square(num11 - yMoveTarget) + MathUtils.Instance.Square(num8 - zMoveTarget);
				if (num12 < num)
				{
					num = (float)num12;
					TmpResultLocation.Y = num11;
					TmpResultLocation.Z = num8;
				}
			}
			num11 = yActor + (double)num10;
			if (Math.Abs(num11) < validHalfHeight)
			{
				double num13 = MathUtils.Instance.Square(num11 - yMoveTarget) + MathUtils.Instance.Square(num8 - zMoveTarget);
				if (num13 < num)
				{
					num = (float)num13;
					TmpResultLocation.Y = num11;
					TmpResultLocation.Z = num8;
				}
			}
		}
		return num < moveOffsetSizeSquared2D * 10.0;
	}

	private (Vector, Rotator, float) GetBestTransformNotHorizontal(float halfHeight, float radius)
	{
		TmpVector1.DeepCopy(SelfToActor);
		Vector? tmpVector = TmpVector1;
		tmpVector.Z += MoveOffset.Z;
		double num = SelfForward.DotProduct(TmpVector1);
		double num2 = MathUtils.Instance.Square(num - (double)radius) / (double)ForwardSizeSquared2D;
		double num3 = MoveOffset.SizeSquared2D();
		float planeHalfWidth = PlaneHalfWidth;
		float planeHalfHeight = PlaneHalfHeight;
		if (num2 >= num3)
		{
			TmpVector2.DeepCopy(Forward2D);
			TmpVector2.MultiplyEqual((double)(float)Math.Sqrt(num3));
			TmpVector1.SubtractionEqual(TmpVector2);
			TmpResultLocation.X = radius;
			TmpResultLocation.Y = MathUtils.Instance.Clamp(SelfRight.DotProduct(TmpVector1), (double)(0f - planeHalfWidth), (double)planeHalfWidth);
			TmpResultLocation.Z = MathUtils.Instance.Clamp(SelfUp.DotProduct(TmpVector1), (double)(0f - planeHalfHeight), (double)planeHalfHeight);
			SelfTransform.TransformPositionNoScale(TmpResultLocation, TmpResultLocation);
			TmpResultLocation.Subtraction(ActorLocation, TmpVector1);
			return (TmpResultLocation, NormalRotator, (float)(MathUtils.Instance.Square(TmpVector1.Size2D() - (double)(float)Math.Sqrt(num3)) + MathUtils.Instance.Square(TmpVector1.Z - MoveOffset.Z)));
		}
		Vector.UpVectorProxy.CrossProduct(SelfForward, TmpVector1);
		Vector.UpVectorProxy.CrossProduct(TmpVector1, TmpVector2);
		TmpVector2.MultiplyEqual((double)((float)Math.Sign(num - (double)radius) * (float)Math.Sqrt(num2 / TmpVector2.SizeSquared())));
		TmpVector2.AdditionEqual(ActorLocation);
		Vector? tmpVector2 = TmpVector2;
		tmpVector2.Z += MoveOffset.Z;
		TmpVector1.MultiplyEqual((double)(float)Math.Sqrt((num3 - num2) / TmpVector1.SizeSquared()));
		TmpVector2.Addition(TmpVector1, TmpVector3);
		SelfTransform.InverseTransformPositionNoScale(TmpVector3, TmpVector3);
		double num4 = MathUtils.Instance.Square(Math.Max(0.0, Math.Abs(TmpVector3.Y) - (double)planeHalfWidth)) + MathUtils.Instance.Square(Math.Max(0.0, Math.Abs(TmpVector3.Z) - (double)planeHalfHeight));
		TmpVector3.Y = (double)Math.Sign(TmpVector3.Y) * Math.Min(Math.Abs(TmpVector3.Y), planeHalfWidth);
		TmpVector3.Z = (double)Math.Sign(TmpVector3.Z) * Math.Min(Math.Abs(TmpVector3.Z), planeHalfHeight);
		TmpVector2.Subtraction(TmpVector1, TmpVector4);
		SelfTransform.InverseTransformPositionNoScale(TmpVector4, TmpVector4);
		double num5 = MathUtils.Instance.Square(Math.Max(0.0, Math.Abs(TmpVector4.Y) - (double)planeHalfWidth)) + MathUtils.Instance.Square(Math.Max(0.0, Math.Abs(TmpVector4.Z) - (double)planeHalfHeight));
		if (num4 > num5 || (Math.Abs(num4 - num5) < 0.10000000149011612 && UKismetMathLibrary.RandomFloat() >= 0.5f))
		{
			num4 = num5;
			TmpVector4.Y = (double)Math.Sign(TmpVector4.Y) * Math.Min(Math.Abs(TmpVector4.Y), planeHalfWidth);
			TmpVector4.Z = (double)Math.Sign(TmpVector4.Z) * Math.Min(Math.Abs(TmpVector4.Z), planeHalfHeight);
			SelfTransform.InverseTransformPositionNoScale(TmpVector4, TmpResultLocation);
		}
		else
		{
			TmpVector3.Y = (double)Math.Sign(TmpVector3.Y) * Math.Min(Math.Abs(TmpVector3.Y), planeHalfWidth);
			TmpVector3.Z = (double)Math.Sign(TmpVector3.Z) * Math.Min(Math.Abs(TmpVector3.Z), planeHalfHeight);
			SelfTransform.InverseTransformPositionNoScale(TmpVector3, TmpResultLocation);
		}
		return (TmpResultLocation, NormalRotator, (float)num4);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPlane.TsSimpleInteractPlane_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleInteractPlane()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleInteractPlane(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleInteractPlane(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	static TsSimpleInteractPlane()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
	}
}
