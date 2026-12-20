#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SplineCurves")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 112)]
public class FSplineCurves : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SplineCurves";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Position;

	private FInterpCurveVector? _Position;

	internal static int __PropertyOffset_Rotation;

	private FInterpCurveQuat? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FInterpCurveVector? _Scale;

	internal static int __PropertyOffset_ReparamTable;

	private FInterpCurveFloat? _ReparamTable;

	internal static int __PropertyOffset_Version;

	public FInterpCurveVector Position
	{
		get
		{
			FastCheckIsValid();
			return _Position ?? (_Position = new FInterpCurveVector(NativePtr + __PropertyOffset_Position, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Position, value.NativePtr);
		}
	}

	public FInterpCurveQuat Rotation
	{
		get
		{
			FastCheckIsValid();
			return _Rotation ?? (_Rotation = new FInterpCurveQuat(NativePtr + __PropertyOffset_Rotation, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveQuat.StaticStruct(), NativePtr + __PropertyOffset_Rotation, value.NativePtr);
		}
	}

	public FInterpCurveVector Scale
	{
		get
		{
			FastCheckIsValid();
			return _Scale ?? (_Scale = new FInterpCurveVector(NativePtr + __PropertyOffset_Scale, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Scale, value.NativePtr);
		}
	}

	public FInterpCurveFloat ReparamTable
	{
		get
		{
			FastCheckIsValid();
			return _ReparamTable ?? (_ReparamTable = new FInterpCurveFloat(NativePtr + __PropertyOffset_ReparamTable, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_ReparamTable, value.NativePtr);
		}
	}

	public unsafe uint Version
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_Version);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_Version) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SplineCurves", ref _ScriptStructPtr);
	}

	public FSplineCurves()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSplineCurves(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSplineCurves(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSplineCurves(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSplineCurves(Pointer, MemoryOwner);
	}
}
