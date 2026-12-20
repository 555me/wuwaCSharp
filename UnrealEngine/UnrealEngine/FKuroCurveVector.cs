using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCurve.KuroCurveVector")]
[UnrealStructLayout(424, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 424)]
public class FKuroCurveVector : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroCurve.KuroCurveVector";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bUseCurve;

	internal static byte __PropertyMask_bUseCurve;

	internal static int __PropertyOffset_Constant;

	public unsafe bool bUseCurve
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCurve) & __PropertyMask_bUseCurve) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCurve) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCurve) & ~__PropertyMask_bUseCurve) | (value ? __PropertyMask_bUseCurve : 0));
		}
	}

	public unsafe FVector Constant
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Constant);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Constant) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroCurve.KuroCurveVector", ref _ScriptStructPtr);
	}

	public FKuroCurveVector()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroCurveVector(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroCurveVector(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroCurveVector(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroCurveVector(Pointer, MemoryOwner);
	}
}
