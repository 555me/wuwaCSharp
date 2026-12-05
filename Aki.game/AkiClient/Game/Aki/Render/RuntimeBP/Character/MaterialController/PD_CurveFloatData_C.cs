using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CurveFloatData.PD_CurveFloatData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_CurveFloatData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CurveFloatData.PD_CurveFloatData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatData;

	private FKuroCurveFloat? _FloatData;

	internal static int __PropertyOffset_Time;

	public FKuroCurveFloat FloatData
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _FloatData;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_FloatData, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_FloatData = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FloatData, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CurveFloatData.PD_CurveFloatData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_CurveFloatData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_CurveFloatData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PD_CurveFloatData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
