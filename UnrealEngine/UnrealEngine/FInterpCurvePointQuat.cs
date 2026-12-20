using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointQuat")]
[UnrealStructLayout(80, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FInterpCurvePointQuat : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointQuat";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_InVal;

	internal static int __PropertyOffset_OutVal;

	internal static int __PropertyOffset_ArriveTangent;

	internal static int __PropertyOffset_LeaveTangent;

	internal static int __PropertyOffset_InterpMode;

	public unsafe float InVal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InVal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InVal) = value;
		}
	}

	public unsafe FQuat OutVal
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_OutVal);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_OutVal) = value;
		}
	}

	public unsafe FQuat ArriveTangent
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_ArriveTangent);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_ArriveTangent) = value;
		}
	}

	public unsafe FQuat LeaveTangent
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_LeaveTangent);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_LeaveTangent) = value;
		}
	}

	public unsafe TEnumAsByte<EInterpCurveMode> InterpMode
	{
		get
		{
			return *(TEnumAsByte<EInterpCurveMode>*)(NativePtr + __PropertyOffset_InterpMode);
		}
		set
		{
			*(TEnumAsByte<EInterpCurveMode>*)(NativePtr + __PropertyOffset_InterpMode) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointQuat", ref _ScriptStructPtr);
	}

	public FInterpCurvePointQuat()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FInterpCurvePointQuat(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FInterpCurvePointQuat(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FInterpCurvePointQuat(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FInterpCurvePointQuat(Pointer, MemoryOwner);
	}
}
