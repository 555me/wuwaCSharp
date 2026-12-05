using System;
using AkiClient.Game.Aki.Core.World;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractHookPoint.TsSimpleInteractHookPoint_C")]
public class TsSimpleInteractHookPoint : TsSimpleInteractBase, IUnrealUObject, IUnrealObject
{
	private static readonly FLinearColor redColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor blueColor = new FLinearColor(0f, 0f, 1f, 1f);

	private const float DRAW_TIME = 0.05f;

	private const float DEFAULT_THICKNESS = 4f;

	private const float DEFAULT_ARROW_SIZE = 20f;

	private const float DRAW_LENGTH = 100f;

	private static readonly FVectorDouble forwardOffset = new FVectorDouble(100.0, 0.0, 0.0);

	private static readonly FVectorDouble upOffset = new FVectorDouble(0.0, 0.0, 100.0);

	private static readonly FColor textColor = new FColor(byte.MaxValue, (byte)128, (byte)128, byte.MaxValue);

	private const float TEXT_SIZE = 80f;

	private const string PROFILE_KEY = "TsSimpleInteractHookPoint_GetBestTransform";

	private Vector? TmpLocation;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractHookPoint.TsSimpleInteractHookPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)this).D_K2_GetActorLocation();
		FTransformDouble val2 = ((AActor)this).D_GetTransform();
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val, val2.TransformPosition(ref forwardOffset), 20f, redColor, 0.05f, 4f);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val, val2.TransformPosition(ref upOffset), 20f, blueColor, 0.05f, 4f);
	}

	protected override void SetText(FVector offset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Text.HorizontalAlignment = TEnumAsByte<EHorizTextAligment>.op_Implicit((EHorizTextAligment)1);
		Text.SetWorldSize(80f);
		Text.SetTextRenderColor(textColor);
		Text.Text = FText.op_Implicit($"HookPoint {TypeId}");
	}

	protected override SSimpleInteractResult OnGetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Vector? actorLocation = ActorLocation;
		FVectorDouble val = actor.D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		ActorLocation.Subtraction(SelfLocation, SelfToActor);
		TmpVector1.X = radius;
		TmpVector1.Y = 0.0;
		TmpVector1.Z = 0.0;
		if (TmpLocation == null)
		{
			TmpLocation = Vector.Create();
		}
		SelfTransform.TransformPosition(TmpVector1, TmpLocation);
		TmpResult.Location = TmpLocation.ToUeVectorOld();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)actor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)ActorLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)TmpResult.Location);
		TmpResult.Success = !TraceElementCommon.Instance.LineTrace(LineTrace, "TsSimpleInteractHookPoint_GetBestTransform");
		((UTraceBaseElement)LineTrace).WorldContextObject = null;
		_ = TmpResult.Success;
		return TmpResult;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractHookPoint.TsSimpleInteractHookPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleInteractHookPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleInteractHookPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleInteractHookPoint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	static TsSimpleInteractHookPoint()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
	}
}
