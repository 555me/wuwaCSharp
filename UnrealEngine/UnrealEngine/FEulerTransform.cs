using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AnimationCore.EulerTransform")]
[UnrealStructLayout(36, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 36)]
public class FEulerTransform : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AnimationCore.EulerTransform";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Scale;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AnimationCore.EulerTransform", ref _ScriptStructPtr);
	}

	public FEulerTransform()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEulerTransform(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEulerTransform(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEulerTransform(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEulerTransform(Pointer, MemoryOwner);
	}
}
