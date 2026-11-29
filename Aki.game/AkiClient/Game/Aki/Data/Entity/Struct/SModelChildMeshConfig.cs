using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Entity.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Entity/Struct/SModelChildMeshConfig.SModelChildMeshConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SModelChildMeshConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Entity/Struct/SModelChildMeshConfig.SModelChildMeshConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_ComponentName;

	internal static int __PropertyOffset_DefaultVisible;

	public TSoftObjectPtr<USkeletalMesh> SkeletalMesh
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string ComponentName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComponentName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComponentName), value);
		}
	}

	public unsafe bool DefaultVisible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultVisible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultVisible) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Entity/Struct/SModelChildMeshConfig.SModelChildMeshConfig", ref _ScriptStructPtr));
	}

	public SModelChildMeshConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SModelChildMeshConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SModelChildMeshConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SModelChildMeshConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SModelChildMeshConfig(Pointer, MemoryOwner);
	}
}
