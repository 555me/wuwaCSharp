using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.EmitterSpawnRule")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FEmitterSpawnRule : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBulletCore.EmitterSpawnRule";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Mode;

	internal static int __PropertyOffset_ParentEmitterName;

	internal static int __PropertyOffset_DelaySeconds;

	public unsafe EEmitterSpawnMode Mode
	{
		get
		{
			return *(EEmitterSpawnMode*)(NativePtr + __PropertyOffset_Mode);
		}
		set
		{
			*(EEmitterSpawnMode*)(NativePtr + __PropertyOffset_Mode) = value;
		}
	}

	public unsafe FName ParentEmitterName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ParentEmitterName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ParentEmitterName) = value;
		}
	}

	public unsafe float DelaySeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DelaySeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DelaySeconds) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBulletCore.EmitterSpawnRule", ref _ScriptStructPtr);
	}

	public FEmitterSpawnRule()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEmitterSpawnRule(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEmitterSpawnRule(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEmitterSpawnRule(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEmitterSpawnRule(Pointer, MemoryOwner);
	}
}
