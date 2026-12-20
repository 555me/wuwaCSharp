using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SplinePoint")]
[UnrealStructLayout(68, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 68)]
public class FSplinePoint : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SplinePoint";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_InputKey;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_ArriveTangent;

	internal static int __PropertyOffset_LeaveTangent;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_Type;

	public unsafe float InputKey
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InputKey);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InputKey) = value;
		}
	}

	public unsafe FVector Position
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public unsafe FVector ArriveTangent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ArriveTangent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ArriveTangent) = value;
		}
	}

	public unsafe FVector LeaveTangent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LeaveTangent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LeaveTangent) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public unsafe FVector Scale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public unsafe TEnumAsByte<ESplinePointType> Type
	{
		get
		{
			return *(TEnumAsByte<ESplinePointType>*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(TEnumAsByte<ESplinePointType>*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SplinePoint", ref _ScriptStructPtr);
	}

	public FSplinePoint()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSplinePoint(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSplinePoint(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSplinePoint(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSplinePoint(Pointer, MemoryOwner);
	}
}
