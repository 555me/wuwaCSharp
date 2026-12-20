using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_RemoveContext")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FKSC_RemoveContext : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_RemoveContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_EntityTypeName;

	internal static int __PropertyOffset_ReasonName;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_IsPreview;

	internal static int __PropertyOffset_EntityIdKillBy;

	internal static int __PropertyOffset_EntityTypeKillBy;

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

	public unsafe FName EntityTypeName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EntityTypeName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EntityTypeName) = value;
		}
	}

	public unsafe FName ReasonName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ReasonName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ReasonName) = value;
		}
	}

	public unsafe FVectorDouble Location
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe bool IsPreview
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsPreview);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsPreview) = value;
		}
	}

	public unsafe int EntityIdKillBy
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityIdKillBy);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityIdKillBy) = value;
		}
	}

	public unsafe FName EntityTypeKillBy
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EntityTypeKillBy);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EntityTypeKillBy) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_RemoveContext", ref _ScriptStructPtr);
	}

	public FKSC_RemoveContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_RemoveContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_RemoveContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_RemoveContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_RemoveContext(Pointer, MemoryOwner);
	}
}
