using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SFloatRangeWithCurve.SFloatRangeWithCurve")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFloatRangeWithCurve : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SFloatRangeWithCurve.SFloatRangeWithCurve";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FromMin;

	internal static int __PropertyOffset_FromMax;

	internal static int __PropertyOffset_ToMin;

	internal static int __PropertyOffset_ToMax;

	internal static int __PropertyOffset_SourceType;

	internal static int __PropertyOffset_EasingType;

	internal static int __PropertyOffset_CurveFloat;

	public unsafe float FromMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FromMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FromMin) = value;
		}
	}

	public unsafe float FromMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FromMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FromMax) = value;
		}
	}

	public unsafe float ToMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToMin) = value;
		}
	}

	public unsafe float ToMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToMax) = value;
		}
	}

	public unsafe ECurveSourceType SourceType
	{
		get
		{
			return (ECurveSourceType)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SourceType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SourceType) = (sbyte)(int)value;
		}
	}

	public unsafe EEasingType EasingType
	{
		get
		{
			return (EEasingType)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_EasingType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_EasingType) = (sbyte)(int)value;
		}
	}

	public unsafe UCurveFloat? CurveFloat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveFloat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveFloat), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SFloatRangeWithCurve.SFloatRangeWithCurve", ref _ScriptStructPtr));
	}

	public SFloatRangeWithCurve()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFloatRangeWithCurve(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFloatRangeWithCurve(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatRangeWithCurve(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatRangeWithCurve(Pointer, MemoryOwner);
	}
}
