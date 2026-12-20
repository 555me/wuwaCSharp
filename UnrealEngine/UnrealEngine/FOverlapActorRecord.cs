using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.OverlapActorRecord")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FOverlapActorRecord : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.OverlapActorRecord";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Area;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_EnterOverlap;

	public unsafe ETriggerAreaType Area
	{
		get
		{
			return *(ETriggerAreaType*)(NativePtr + __PropertyOffset_Area);
		}
		set
		{
			*(ETriggerAreaType*)(NativePtr + __PropertyOffset_Area) = value;
		}
	}

	public unsafe AActor? Actor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Actor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Actor), value);
		}
	}

	public unsafe bool EnterOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnterOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnterOverlap) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.OverlapActorRecord", ref _ScriptStructPtr);
	}

	public FOverlapActorRecord()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FOverlapActorRecord(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOverlapActorRecord(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FOverlapActorRecord(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FOverlapActorRecord(Pointer, MemoryOwner);
	}
}
