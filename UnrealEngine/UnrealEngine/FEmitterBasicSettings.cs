using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.EmitterBasicSettings")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FEmitterBasicSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBulletCore.EmitterBasicSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SpawnPositionOffset;

	internal static int __PropertyOffset_InitialRotationOffset;

	internal static int __PropertyOffset_StartDelay;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_FireInterval;

	internal static int __PropertyOffset_MaxFireCount;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_NumPerShot;

	internal static int __PropertyOffset_bKeepFormation;

	internal static int __PropertyOffset_InheritVelocityFactor;

	public unsafe FVector SpawnPositionOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SpawnPositionOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SpawnPositionOffset) = value;
		}
	}

	public unsafe FRotator InitialRotationOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_InitialRotationOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_InitialRotationOffset) = value;
		}
	}

	public unsafe float StartDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartDelay) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float FireInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FireInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FireInterval) = value;
		}
	}

	public unsafe int MaxFireCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxFireCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxFireCount) = value;
		}
	}

	public unsafe long BulletId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_BulletId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_BulletId) = value;
		}
	}

	public unsafe int NumPerShot
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumPerShot);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumPerShot) = value;
		}
	}

	public unsafe bool bKeepFormation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKeepFormation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKeepFormation) = value;
		}
	}

	public unsafe float InheritVelocityFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InheritVelocityFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InheritVelocityFactor) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBulletCore.EmitterBasicSettings", ref _ScriptStructPtr);
	}

	public FEmitterBasicSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEmitterBasicSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEmitterBasicSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEmitterBasicSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEmitterBasicSettings(Pointer, MemoryOwner);
	}
}
