using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_SpawnEntity")]
[UnrealStructLayout(96, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FKSC_SpawnEntity : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_SpawnEntity";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_EntityTrans;

	internal static int __PropertyOffset_IsUseAbsoluteTrans;

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public unsafe FTransformDouble EntityTrans
	{
		get
		{
			return *(FTransformDouble*)(NativePtr + __PropertyOffset_EntityTrans);
		}
		set
		{
			*(FTransformDouble*)(NativePtr + __PropertyOffset_EntityTrans) = value;
		}
	}

	public unsafe bool IsUseAbsoluteTrans
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUseAbsoluteTrans);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUseAbsoluteTrans) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_SpawnEntity", ref _ScriptStructPtr);
	}

	public FKSC_SpawnEntity()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_SpawnEntity(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_SpawnEntity(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_SpawnEntity(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_SpawnEntity(Pointer, MemoryOwner);
	}
}
