using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.RealCurve")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 112)]
public class FRealCurve : FIndexedCurve, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.RealCurve";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DefaultValue;

	internal static int __PropertyOffset_PreInfinityExtrap;

	internal static int __PropertyOffset_PostInfinityExtrap;

	public unsafe float DefaultValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultValue) = value;
		}
	}

	public unsafe TEnumAsByte<ERichCurveExtrapolation> PreInfinityExtrap
	{
		get
		{
			return *(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PreInfinityExtrap);
		}
		set
		{
			*(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PreInfinityExtrap) = value;
		}
	}

	public unsafe TEnumAsByte<ERichCurveExtrapolation> PostInfinityExtrap
	{
		get
		{
			return *(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PostInfinityExtrap);
		}
		set
		{
			*(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PostInfinityExtrap) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.RealCurve", ref _ScriptStructPtr);
	}

	public FRealCurve()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRealCurve(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRealCurve(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRealCurve(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRealCurve(Pointer, MemoryOwner);
	}
}
