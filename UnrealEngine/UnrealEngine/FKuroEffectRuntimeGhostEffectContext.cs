using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectRuntimeGhostEffectContext")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FKuroEffectRuntimeGhostEffectContext : FKuroSkeletalMeshEffectContext, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroEffectRuntimeGhostEffectContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SpawnRate;

	internal static int __PropertyOffset_UseSpawnRate;

	internal static int __PropertyOffset_SpawnInterval;

	internal static int __PropertyOffset_GhostLifeTime;

	internal static int __PropertyOffset_UseBaseColorTex;

	public unsafe float SpawnRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpawnRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpawnRate) = value;
		}
	}

	public unsafe bool UseSpawnRate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseSpawnRate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseSpawnRate) = value;
		}
	}

	public unsafe float SpawnInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpawnInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpawnInterval) = value;
		}
	}

	public unsafe float GhostLifeTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GhostLifeTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GhostLifeTime) = value;
		}
	}

	public unsafe bool UseBaseColorTex
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseBaseColorTex);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseBaseColorTex) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectRuntimeGhostEffectContext", ref _ScriptStructPtr);
	}

	public FKuroEffectRuntimeGhostEffectContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectRuntimeGhostEffectContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectRuntimeGhostEffectContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectRuntimeGhostEffectContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectRuntimeGhostEffectContext(Pointer, MemoryOwner);
	}
}
