using System;
using AkiClient.Game.Aki.Core.World;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPoint.TsSimpleInteractPoint_C")]
public class TsSimpleInteractPoint : TsSimpleInteractBase, IUnrealUObject, IUnrealObject
{
	private static readonly FLinearColor RedColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor BlueColor = new FLinearColor(0f, 0f, 1f, 1f);

	private const float DRAW_TIME = 0.05f;

	private const float DEFAULT_THICKNESS = 4f;

	private const float DEFAULT_ARROW_SIZE = 20f;

	private const float DRAW_LENGTH = 100f;

	[StaticVariableRuleIgnore]
	private static readonly Vector ForwardOffset = Vector.Create(100.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	private static readonly Vector UpOffset = Vector.Create(0.0, 0.0, 100.0);

	private static readonly FColor TextColor = new FColor(byte.MaxValue, (byte)128, (byte)128, byte.MaxValue);

	private const float TEXT_SIZE = 80f;

	private const string PROFILE_KEY = "TsSimpleInteractPoint_GetBestTransform";

	private Rotator? OutRotator;

	private Vector? TmpLocation;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPoint.TsSimpleInteractPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_OnWall;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OnWall
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnWall);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnWall) = value;
		}
	}

	protected override void OnBeginPlay()
	{
		OutRotator = Rotator.Create();
		TmpLocation = Vector.Create();
		base.OnBeginPlay();
	}

	protected override bool CheckLegal()
	{
		return true;
	}

	protected override void OnDraw()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)this).D_K2_GetActorLocation();
		FTransformDouble val2 = ((AActor)this).D_GetTransform();
		if (OnWall)
		{
			FVectorDouble val3 = ForwardOffset.ToUeVector(false);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val, val2.TransformPosition(ref val3), 20f, RedColor, 0.05f, 4f);
		}
		else
		{
			FVectorDouble val3 = UpOffset.ToUeVector(false);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val, val2.TransformPosition(ref val3), 20f, BlueColor, 0.05f, 4f);
		}
	}

	protected override void SetText(FVector offset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Text.HorizontalAlignment = TEnumAsByte<EHorizTextAligment>.op_Implicit((EHorizTextAligment)1);
		Text.SetWorldSize(80f);
		Text.SetTextRenderColor(TextColor);
		Text.Text = FText.op_Implicit($"Point {TypeId}");
	}

	protected override SSimpleInteractResult OnGetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		UpdateData();
		Vector? actorLocation = ActorLocation;
		FVectorDouble val = actor.D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		ActorLocation.Subtraction(SelfLocation, SelfToActor);
		if (OnWall && MathUtils.Instance.DotProduct((IVector)(object)SelfToActor, (IVector)(object)((AActor)this).GetActorForwardVector()) > (double)radius)
		{
			return TmpResult;
		}
		if (OnWall)
		{
			TmpVector1.X = radius;
			TmpVector1.Y = 0.0;
			TmpVector1.Z = 0.0;
		}
		else
		{
			TmpVector1.X = 0.0;
			TmpVector1.Y = 0.0;
			TmpVector1.Z = halfHeight;
		}
		SelfTransform.TransformPosition(TmpVector1, TmpLocation);
		TmpResult.Location = TmpLocation.ToUeVectorOld();
		if (!OnWall)
		{
			TmpResult.Success = true;
			MoveOffset.FromUeVector(ref moveOffset);
			SelfLocation.Subtraction(ActorLocation, TmpVector1);
			TmpResult.SquaredOffsetLength = (float)(MathUtils.Instance.Square(SelfToActor.Size2D() - MoveOffset.Size2D()) + MathUtils.Instance.Square(SelfToActor.Z + MoveOffset.Z));
			SelfTransform.GetRotation().RotateVector(Vector.UpVectorProxy, TmpVector2);
			MathUtils.Instance.LookRotationForwardFirst(TmpVector1, TmpVector2, (object)OutRotator);
			TmpResult.Rotator = OutRotator.ToUeRotator();
			return TmpResult;
		}
		UTraceLineElement lineTrace = LineTrace;
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)actor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)ActorLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)TmpResult.Location);
		TmpResult.Success = !TraceElementCommon.Instance.LineTrace(lineTrace, "TsSimpleInteractPoint_GetBestTransform");
		((UTraceBaseElement)lineTrace).WorldContextObject = null;
		if (!TmpResult.Success)
		{
			return TmpResult;
		}
		MoveOffset.FromUeVector(ref moveOffset);
		SelfLocation.Subtraction(ActorLocation, TmpVector1);
		TmpResult.SquaredOffsetLength = (float)(MathUtils.Instance.Square(SelfToActor.Size2D() - MoveOffset.Size2D()) + MathUtils.Instance.Square(SelfToActor.Z + MoveOffset.Z));
		Quat rotation = SelfTransform.GetRotation();
		rotation.RotateVector(Vector.ForwardVectorProxy, TmpVector1);
		rotation.RotateVector(Vector.UpVectorProxy, TmpVector2);
		TmpVector1.UnaryNegation(TmpVector1);
		MathUtils.Instance.LookRotationForwardFirst(TmpVector1, TmpVector2, (object)OutRotator);
		TmpResult.Rotator = OutRotator.ToUeRotator();
		return TmpResult;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractPoint.TsSimpleInteractPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleInteractPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleInteractPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleInteractPoint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	static TsSimpleInteractPoint()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
	}
}
