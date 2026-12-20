#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroShaderReadiness.KuroShaderPakTarget")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FKuroShaderPakTarget : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroShaderReadiness.KuroShaderPakTarget";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ChunkId;

	internal static int __PropertyOffset_PakPath;

	internal static int __PropertyOffset_MountOrder;

	internal static int __PropertyOffset_RequiredFinalPaths;

	private TArray<string>? _RequiredFinalPaths;

	public unsafe int ChunkId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ChunkId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ChunkId) = value;
		}
	}

	public unsafe string PakPath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_PakPath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_PakPath), value);
		}
	}

	public unsafe int MountOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MountOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MountOrder) = value;
		}
	}

	public TArray<string> RequiredFinalPaths
	{
		get
		{
			FastCheckIsValid();
			return _RequiredFinalPaths ?? (_RequiredFinalPaths = new TArray<string>(NativePtr + __PropertyOffset_RequiredFinalPaths, MemoryOwner ?? this));
		}
		set
		{
			RequiredFinalPaths.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroShaderReadiness.KuroShaderPakTarget", ref _ScriptStructPtr);
	}

	public FKuroShaderPakTarget()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroShaderPakTarget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroShaderPakTarget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroShaderPakTarget(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroShaderPakTarget(Pointer, MemoryOwner);
	}
}
