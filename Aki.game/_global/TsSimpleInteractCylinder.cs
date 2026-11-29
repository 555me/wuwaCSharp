using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.World;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractCylinder.TsSimpleInteractCylinder_C")]
public class TsSimpleInteractCylinder : TsSimpleInteractBase, IUnrealUObject, IUnrealObject
{
	private class AngleLimitClass
	{
		public readonly List<float[]> Limits = new List<float[]>();

		public (float, float) GetAngleFromLimits(float angle)
		{
			if (Limits.Count == 0)
			{
				return (angle, 0f);
			}
			float num = 360f;
			float item = 360f;
			foreach (float[] limit in Limits)
			{
				if (limit[2] == 0f)
				{
					float num2 = limit[0] - angle;
					if (num2 > 0f)
					{
						if (num > num2)
						{
							num = num2;
							item = limit[0];
						}
						continue;
					}
					num2 = angle - limit[1];
					if (num2 > 0f)
					{
						if (num > num2)
						{
							num = num2;
							item = limit[0];
						}
						continue;
					}
					return (angle, 0f);
				}
				int num3 = 0;
				float num4 = limit[0] - angle;
				if (num4 > 0f)
				{
					if (num > num4)
					{
						num = num4;
						item = limit[0];
					}
					num3++;
				}
				num4 = angle - limit[1];
				if (num4 > 0f)
				{
					if (num > num4)
					{
						num = num4;
						item = limit[0];
					}
					num3++;
				}
				if (num3 >= 2)
				{
					continue;
				}
				return (angle, 0f);
			}
			return (item, num);
		}
	}

	private static readonly FLinearColor redColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor yellowColor = new FLinearColor(1f, 1f, 0f, 1f);

	private static readonly FLinearColor greenColor = new FLinearColor(0f, 1f, 0f, 1f);

	private const float DRAW_TIME = 0.05f;

	private const float DEFAULT_THICKNESS = 4f;

	private const float DEFAULT_ARROW_SIZE = 50f;

	private const float NOT_INTRO_SIZE = 1.5f;

	private const float DRAW_ANGLE_PERIOD = 10f;

	private static readonly FColor textColor = new FColor(byte.MaxValue, (byte)128, (byte)128, byte.MaxValue);

	private const float TEXT_SIZE = 200f;

	private const float CHECK_ANGLE_PERIODIC = 1f;

	private const float MINUS_180 = -180f;

	private const float TRY_GET_ANGLE_PERIODIC = 15f;

	private const string PROFILE_KEY_CEHCK_LEGAL = "TsSimpleInteractCylinder_CheckLegal";

	private const string PROFILE_KEY = "TsSimpleInteractCylindere_GetBestTransform";

	private Vector? SelfForward;

	private Vector? SelfRight;

	private Vector? SelfUp;

	private AngleLimitClass? AngleLimit;

	private float? ActorAngleInSelf;

	private Vector? TmpResultLocation;

	private Vector? ActorFinalUp;

	private Vector? TmpLocation;

	private Rotator? TmpRotator;

	private Vector? StartLocation;

	private Vector? EndLocation;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractCylinder.TsSimpleInteractCylinder_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CylinderHalfHeight;

	private static int __PropertyOffset_CylinderRadius;

	private static int __PropertyOffset_Intro;

	private static int __PropertyOffset_Angle;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CylinderHalfHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CylinderHalfHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CylinderHalfHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CylinderRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CylinderRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CylinderRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Intro
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intro);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intro) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Angle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle) = value;
		}
	}

	protected override void OnBeginPlay()
	{
		SelfForward = Vector.Create();
		SelfRight = Vector.Create();
		SelfUp = Vector.Create();
		AngleLimit = new AngleLimitClass();
		TmpResultLocation = Vector.Create();
		TmpLocation = Vector.Create();
		TmpRotator = Rotator.Create();
		StartLocation = Vector.Create();
		EndLocation = Vector.Create();
		ActorFinalUp = Vector.Create();
		base.OnBeginPlay();
	}

	protected override void UpdateData()
	{
		base.UpdateData();
		Quat rotation = SelfTransform.GetRotation();
		rotation.RotateVector(Vector.ForwardVectorProxy, SelfForward);
		rotation.RotateVector(Vector.RightVectorProxy, SelfRight);
		SelfForward.CrossProduct(SelfRight, SelfUp);
		if (SelfUp.Z < 0.0)
		{
			ActorFinalUp.Set(0.0 - SelfUp.X, 0.0 - SelfUp.Y, 0.0 - SelfUp.Z);
		}
		else
		{
			ActorFinalUp.Set(SelfUp.X, SelfUp.Y, SelfUp.Z);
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
		float num = Math.Min(180f, Angle);
		int num2 = (int)Math.Ceiling(num * 2f / 1f) + 1;
		float num3 = ((num2 > 1) ? (num * 2f / (float)(num2 - 1) * ((float)Math.PI / 180f)) : 0f);
		float num4 = (0f - num) * ((float)Math.PI / 180f);
		for (int i = 0; i < num2; i++)
		{
			TmpLocation.X = (float)Math.Cos(num4) * CylinderRadius;
			TmpLocation.Y = (float)Math.Sin(num4) * CylinderRadius;
			TmpLocation.Z = 0f - CylinderHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			TmpLocation.Z = CylinderHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
			((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)this;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)StartLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)EndLocation);
			if (TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractCylinder_CheckLegal"))
			{
				return false;
			}
			num4 += num3;
		}
		return true;
	}

	protected override void OnDraw()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		if (LineTrace == null)
		{
			InitTraceInfo();
		}
		FLinearColor val = (IsLegal ? greenColor : yellowColor);
		float num = Math.Min(180f, Angle);
		int num2 = (int)Math.Floor(num * 2f / 10f) + 1;
		float num3 = ((num2 > 1) ? (num * 2f / (float)(num2 - 1) * ((float)Math.PI / 180f)) : 0f);
		float num4 = (0f - num) * ((float)Math.PI / 180f);
		Vector val2 = Vector.Create();
		Vector val3 = Vector.Create();
		Vector val4 = Vector.Create();
		Vector val5 = Vector.Create();
		for (int i = 0; i < num2; i++)
		{
			TmpLocation.X = (float)Math.Cos(num4) * CylinderRadius;
			TmpLocation.Y = (float)Math.Sin(num4) * CylinderRadius;
			TmpLocation.Z = 0f - CylinderHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			TmpLocation.Z = CylinderHalfHeight;
			SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, StartLocation.ToUeVector(false), EndLocation.ToUeVector(false), val, 0.05f, 4f);
			if (i == 0)
			{
				val2.DeepCopy(StartLocation);
				val3.DeepCopy(EndLocation);
			}
			else
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, val4.ToUeVector(false), StartLocation.ToUeVector(false), val, 0.05f, 4f);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, val5.ToUeVector(false), EndLocation.ToUeVector(false), val, 0.05f, 4f);
			}
			val4.DeepCopy(StartLocation);
			val5.DeepCopy(EndLocation);
			num4 += num3;
		}
		if (Angle >= 180f)
		{
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, val4.ToUeVector(false), val2.ToUeVector(false), val, 0.05f, 4f);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, val5.ToUeVector(false), val3.ToUeVector(false), val, 0.05f, 4f);
		}
		for (float num5 = 0f; (double)num5 < Math.PI * 2.0; num5 += (float)Math.PI / 2f)
		{
			TmpLocation.X = (float)Math.Cos(num5) * CylinderRadius;
			TmpLocation.Y = (float)Math.Sin(num5) * CylinderRadius;
			TmpLocation.Z = 0.0;
			SelfTransform.TransformPositionNoScale(TmpLocation, StartLocation);
			Vector? tmpLocation = TmpLocation;
			tmpLocation.X *= (double)(Intro ? 0.5f : 1.5f);
			Vector? tmpLocation2 = TmpLocation;
			tmpLocation2.Y *= (double)(Intro ? 0.5f : 1.5f);
			SelfTransform.TransformPositionNoScale(TmpLocation, EndLocation);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, StartLocation.ToUeVector(false), EndLocation.ToUeVector(false), 50f, redColor, 0.05f, 4f);
		}
	}

	protected override void SetText(FVector offset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Text.HorizontalAlignment = TEnumAsByte<EHorizTextAligment>.op_Implicit((EHorizTextAligment)1);
		Text.SetWorldSize(200f);
		Text.SetTextRenderColor(textColor);
		Text.Text = FText.op_Implicit($"Cylinder {TypeId}");
	}

	protected override SSimpleInteractResult OnGetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		UpdateData();
		SSimpleInteractResult tmpResult = TmpResult;
		float num = (Intro ? (CylinderRadius - radius) : (CylinderRadius + radius));
		if (num <= 0f)
		{
			tmpResult.Success = false;
			return tmpResult;
		}
		Vector? actorLocation = ActorLocation;
		FVectorDouble val = actor.D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		ActorLocation.Subtraction(SelfLocation, SelfToActor);
		MoveOffset.FromUeVector(ref moveOffset);
		if (!CalAngleLimit(num))
		{
			tmpResult.Success = false;
			return tmpResult;
		}
		TmpVector1.DeepCopy(ActorLocation);
		Vector? tmpVector = TmpVector1;
		tmpVector.Z += MoveOffset.Z;
		double num2 = MoveOffset.SizeSquared2D();
		float num3 = (float)ActorLocation.Z + (float)MoveOffset.Z;
		float num4 = CylinderHalfHeight / (float)SelfUp.Z;
		double num5 = 1E+50;
		tmpResult.Success = false;
		int num6 = 1;
		foreach (float[] limit in AngleLimit.Limits)
		{
			float num7 = limit[1] - limit[0];
			if (limit[2] > 0f)
			{
				num7 += 360f;
			}
			int num8 = (int)Math.Ceiling(num7 / 15f) + 1;
			float num9 = num7 / (float)(num8 - 1) * ((float)Math.PI / 180f);
			float num10 = limit[0] * ((float)Math.PI / 180f);
			for (int i = 0; i < num8; i++)
			{
				SelfForward.Multiply(Math.Cos(num10) * (double)num, TmpVector3);
				SelfRight.Multiply(Math.Sin(num10) * (double)num, TmpVector4);
				TmpVector3.AdditionEqual(TmpVector4);
				TmpVector3.AdditionEqual(SelfLocation);
				double value = (double)num3 - TmpVector3.Z;
				SelfUp.Multiply((double)Math.Sign(value) * Math.Min(Math.Abs(value), num4) / SelfUp.Z, TmpVector4);
				TmpVector3.AdditionEqual(TmpVector4);
				double num11 = Vector.DistSquared2D(TmpVector1, TmpVector3);
				double num12 = MathUtils.Instance.Square(TmpVector1.Z - TmpVector3.Z) + num11 + num2 - 2.0 * Math.Sqrt(num11 * num2);
				if (Math.Abs(num5 - num12) < 0.0001)
				{
					num6++;
					if (Random.Shared.NextDouble() * (double)num6 < 1.0)
					{
						TmpResultLocation.DeepCopy(TmpVector3);
					}
				}
				else if (num5 > num12)
				{
					num6 = 1;
					num5 = num12;
					tmpResult.Success = true;
					TmpResultLocation.DeepCopy(TmpVector3);
				}
				num10 += num9;
			}
		}
		if (!tmpResult.Success)
		{
			return tmpResult;
		}
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)actor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)ActorLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)TmpResultLocation);
		tmpResult.Success = !TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractCylindere_GetBestTransform");
		((UTraceBaseElement)LineTrace).WorldContextObject = null;
		if (!tmpResult.Success)
		{
			return tmpResult;
		}
		tmpResult.Location = TmpResultLocation.ToUeVectorOld();
		tmpResult.SquaredOffsetLength = (float)num5;
		if (Intro)
		{
			TmpResultLocation.Subtraction(SelfLocation, TmpVector1);
		}
		else
		{
			SelfLocation.Subtraction(TmpResultLocation, TmpVector1);
		}
		MathUtils.Instance.LookRotationUpFirst(TmpVector1, ActorFinalUp, (object)TmpRotator);
		tmpResult.Rotator = TmpRotator.ToUeRotator();
		return tmpResult;
	}

	private bool CalAngleLimit(float cylinderRadius)
	{
		AngleLimit.Limits.Clear();
		SelfTransform.InverseTransformPositionNoScale(ActorLocation, TmpVector1);
		Vector tmpVector = TmpVector1;
		double num = (double)(cylinderRadius * cylinderRadius) / tmpVector.SizeSquared2D();
		if (num >= 1.0)
		{
			if (!Intro)
			{
				return false;
			}
			if (Angle < 180f)
			{
				AngleLimit.Limits.Add(new float[3]
				{
					0f - Angle,
					Angle,
					0f
				});
			}
			else
			{
				AngleLimit.Limits.Add(new float[3] { -180f, 180f, 0f });
			}
			return true;
		}
		double num2 = Math.Acos(Math.Sqrt(num)) * 57.295780181884766;
		ActorAngleInSelf = (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)tmpVector);
		float num3 = 0f;
		float num4 = 0f;
		if (Intro)
		{
			num4 = (float)((double)ActorAngleInSelf.Value - num2);
			if (num4 < -180f)
			{
				num4 += 360f;
			}
			num3 = (float)((double)ActorAngleInSelf.Value + num2);
			if (num3 > 180f)
			{
				num3 -= 360f;
			}
		}
		else
		{
			num3 = (float)((double)ActorAngleInSelf.Value - num2);
			if (num3 < -180f)
			{
				num3 += 360f;
			}
			num4 = (float)((double)ActorAngleInSelf.Value + num2);
			if (num4 > 180f)
			{
				num4 -= 360f;
			}
		}
		if (Angle < 180f)
		{
			if (num3 < num4)
			{
				num3 = Math.Max(num3, 0f - Angle);
				num4 = Math.Min(num4, Angle);
				if (num3 > num4)
				{
					return false;
				}
				AngleLimit.Limits.Add(new float[3] { num3, num4, 0f });
				return true;
			}
			if (num3 <= Angle && num4 >= 0f - Angle)
			{
				AngleLimit.Limits.Add(new float[3] { num3, Angle, 0f });
			}
			if (num4 <= Angle && num4 >= 0f - Angle)
			{
				AngleLimit.Limits.Add(new float[3]
				{
					0f - Angle,
					num4,
					0f
				});
			}
			if (AngleLimit.Limits.Count == 0)
			{
				if (num3 * num4 < 0f)
				{
					return false;
				}
				AngleLimit.Limits.Add(new float[3]
				{
					0f - Angle,
					Angle,
					0f
				});
			}
			return true;
		}
		AngleLimit.Limits.Add(new float[3]
		{
			num3,
			num4,
			(!(num3 < num4)) ? 1 : 0
		});
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractCylinder.TsSimpleInteractCylinder_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleInteractCylinder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleInteractCylinder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleInteractCylinder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	static TsSimpleInteractCylinder()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
	}
}
