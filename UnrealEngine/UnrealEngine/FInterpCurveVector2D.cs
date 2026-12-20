#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.InterpCurveVector2D")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FInterpCurveVector2D : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.InterpCurveVector2D";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Points;

	private TArray<FInterpCurvePointVector2D>? _Points;

	internal static int __PropertyOffset_bIsLooped;

	internal static int __PropertyOffset_LoopKeyOffset;

	public TArray<FInterpCurvePointVector2D> Points
	{
		get
		{
			FastCheckIsValid();
			return _Points ?? (_Points = new TArray<FInterpCurvePointVector2D>(NativePtr + __PropertyOffset_Points, MemoryOwner ?? this));
		}
		set
		{
			Points.CopyAssign(value);
		}
	}

	public unsafe bool bIsLooped
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsLooped);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsLooped) = value;
		}
	}

	public unsafe float LoopKeyOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LoopKeyOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LoopKeyOffset) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurveVector2D", ref _ScriptStructPtr);
	}

	public FInterpCurveVector2D()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FInterpCurveVector2D(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FInterpCurveVector2D(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FInterpCurveVector2D(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FInterpCurveVector2D(Pointer, MemoryOwner);
	}
}
