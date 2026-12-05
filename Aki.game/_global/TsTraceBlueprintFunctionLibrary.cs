using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsTraceBlueprintFunctionLibrary.TsTraceBlueprintFunctionLibrary_C")]
public class TsTraceBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SphereDetect_FunctionParams
	{
		[FieldOffset(0)]
		public float radius;

		[FieldOffset(8)]
		public FVectorDouble start;

		[FieldOffset(32)]
		public FVectorDouble end;

		[FieldOffset(56)]
		public byte objectTypes;

		[FieldOffset(72)]
		public bool isSingle;

		[FieldOffset(73)]
		public bool debugDraw;

		[FieldOffset(80)]
		public nint __WorldContext;

		[FieldOffset(88)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __BoxDetect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector halfSize;

		[FieldOffset(16)]
		public FVectorDouble start;

		[FieldOffset(40)]
		public FVectorDouble end;

		[FieldOffset(64)]
		public byte objectTypes;

		[FieldOffset(80)]
		public bool isSingle;

		[FieldOffset(81)]
		public bool debugDraw;

		[FieldOffset(88)]
		public nint __WorldContext;

		[FieldOffset(96)]
		public bool __Result;
	}

	private static UTraceSphereElement? SphereElement;

	private static UTraceBoxElement? BoxElement;

	[StaticVariableRuleIgnore]
	private static readonly Vector LookVector;

	[StaticVariableRuleIgnore]
	private static readonly Quat LookQuat;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsTraceBlueprintFunctionLibrary.TsTraceBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsTraceBlueprintFunctionLibrary()
	{
		SphereElement = null;
		BoxElement = null;
		LookVector = Vector.Create();
		LookQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool SphereDetect(float radius, FVectorDouble start, FVectorDouble end, ref TArray<TEnumAsByte<EObjectTypeQuery>> objectTypes, bool isSingle = true, bool debugDraw = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		if (SphereElement == null)
		{
			SphereElement = new UTraceSphereElement();
		}
		UTraceSphereElement sphereElement = SphereElement;
		sphereElement.Radius = radius;
		((UTraceBaseElement)sphereElement).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)sphereElement).SetStartLocation(start.X, start.Y, start.Z);
		((UTraceBaseElement)sphereElement).SetEndLocation(end.X, end.Y, end.Z);
		((UTraceBaseElement)sphereElement).SetObjectTypesQuery(ref objectTypes);
		((UTraceBaseElement)sphereElement).bIsSingle = isSingle;
		if (debugDraw)
		{
			((UTraceBaseElement)sphereElement).SetDrawDebugTrace((EDrawDebugTrace)2);
			((UTraceBaseElement)sphereElement).DrawTime = 1f;
		}
		return TraceElementCommon.Instance.SphereTrace(sphereElement, "SphereDetect");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool BoxDetect(FVector halfSize, FVectorDouble start, FVectorDouble end, ref TArray<TEnumAsByte<EObjectTypeQuery>> objectTypes, bool isSingle = true, bool debugDraw = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		if (BoxElement == null)
		{
			BoxElement = new UTraceBoxElement();
		}
		UTraceBoxElement boxElement = BoxElement;
		((UTraceBaseElement)boxElement).WorldContextObject = (UObject)(object)GlobalData.World;
		boxElement.SetBoxHalfSize(halfSize.X, halfSize.Y, halfSize.Z);
		((UTraceBaseElement)boxElement).SetStartLocation(start.X, start.Y, start.Z);
		((UTraceBaseElement)boxElement).SetEndLocation(end.X, end.Y, end.Z);
		LookVector.FromUeVector(ref end);
		Vector lookVector = LookVector;
		lookVector.X -= end.X;
		Vector lookVector2 = LookVector;
		lookVector2.Y -= end.Y;
		Vector lookVector3 = LookVector;
		lookVector3.Z -= end.Z;
		LookVector.Normalize(9.99999993922529E-09);
		MathUtils.Instance.LookRotationUpFirst(LookVector, Vector.UpVectorProxy, (object)LookQuat);
		Rotator val = LookQuat.Rotator((Rotator)null);
		boxElement.SetBoxOrientation(val.Pitch, val.Yaw, val.Roll);
		((UTraceBaseElement)boxElement).SetObjectTypesQuery(ref objectTypes);
		((UTraceBaseElement)boxElement).bIsSingle = isSingle;
		if (debugDraw)
		{
			((UTraceBaseElement)boxElement).SetDrawDebugTrace((EDrawDebugTrace)2);
			((UTraceBaseElement)boxElement).DrawTime = 1f;
		}
		return TraceElementCommon.Instance.BoxTrace(boxElement, "BoxDetect");
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SphereElement = null;
		BoxElement = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsTraceBlueprintFunctionLibrary.TsTraceBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTraceBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTraceBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTraceBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SphereDetect_Implementation(__SphereDetect_FunctionParams* __Params)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TArray<TEnumAsByte<EObjectTypeQuery>> objectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>((nint)(&__Params->objectTypes), true, true);
		__Params->__Result = SphereDetect(__Params->radius, __Params->start, __Params->end, ref objectTypes, __Params->isSingle, __Params->debugDraw);
		if (objectTypes != null)
		{
			((UnrealProxyObject)objectTypes).CopyTo((nint)(&__Params->objectTypes), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_BoxDetect_Implementation(__BoxDetect_FunctionParams* __Params)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TArray<TEnumAsByte<EObjectTypeQuery>> objectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>((nint)(&__Params->objectTypes), true, true);
		__Params->__Result = BoxDetect(__Params->halfSize, __Params->start, __Params->end, ref objectTypes, __Params->isSingle, __Params->debugDraw);
		if (objectTypes != null)
		{
			((UnrealProxyObject)objectTypes).CopyTo((nint)(&__Params->objectTypes), default(UScriptStructStackOnlyPtr));
		}
	}
}
