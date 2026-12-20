using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroInteractionEffectNDCConfigBase")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FKuroInteractionEffectNDCConfigBase : FTableRowBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInteractionEffect.KuroInteractionEffectNDCConfigBase";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bEnableNDC;

	internal static int __PropertyOffset_SpawnNum;

	internal static int __PropertyOffset_HeightClamp;

	internal static int __PropertyOffset_Weight;

	internal static int __PropertyOffset_MoveSpawn;

	internal static int __PropertyOffset_WeaponSpawn;

	internal static int __PropertyOffset_EffectIndex;

	internal static int __PropertyOffset_TypeIndex;

	internal static int __PropertyOffset_PlayerSpawnOffset;

	internal static int __PropertyOffset_LeafTextureIndex;

	public unsafe bool bEnableNDC
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableNDC);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableNDC) = value;
		}
	}

	public unsafe float SpawnNum
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpawnNum);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpawnNum) = value;
		}
	}

	public unsafe float HeightClamp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HeightClamp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HeightClamp) = value;
		}
	}

	public unsafe float Weight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Weight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Weight) = value;
		}
	}

	public unsafe float MoveSpawn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveSpawn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveSpawn) = value;
		}
	}

	public unsafe float WeaponSpawn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WeaponSpawn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WeaponSpawn) = value;
		}
	}

	public unsafe int EffectIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EffectIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EffectIndex) = value;
		}
	}

	public unsafe float TypeIndex
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TypeIndex);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TypeIndex) = value;
		}
	}

	public unsafe FVector PlayerSpawnOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PlayerSpawnOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PlayerSpawnOffset) = value;
		}
	}

	public unsafe int LeafTextureIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LeafTextureIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LeafTextureIndex) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInteractionEffect.KuroInteractionEffectNDCConfigBase", ref _ScriptStructPtr);
	}

	public FKuroInteractionEffectNDCConfigBase()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroInteractionEffectNDCConfigBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroInteractionEffectNDCConfigBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroInteractionEffectNDCConfigBase(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroInteractionEffectNDCConfigBase(Pointer, MemoryOwner);
	}
}
