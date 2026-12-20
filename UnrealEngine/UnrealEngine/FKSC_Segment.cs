using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Segment")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKSC_Segment : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Segment";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PointA;

	internal static int __PropertyOffset_PointB;

	public unsafe FVector PointA
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PointA);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PointA) = value;
		}
	}

	public unsafe FVector PointB
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PointB);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PointB) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_Segment", ref _ScriptStructPtr);
	}

	public FKSC_Segment()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_Segment(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_Segment(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_Segment(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_Segment(Pointer, MemoryOwner);
	}
}
