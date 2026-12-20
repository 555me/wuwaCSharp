using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_HeadHpContext")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FKSC_HeadHpContext : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_HeadHpContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActionType;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_CurHp;

	internal static int __PropertyOffset_MaxHp;

	internal static int __PropertyOffset_Shield;

	internal static int __PropertyOffset_HeadUiType;

	public unsafe EKSC_HeadHpContextType ActionType
	{
		get
		{
			return *(EKSC_HeadHpContextType*)(NativePtr + __PropertyOffset_ActionType);
		}
		set
		{
			*(EKSC_HeadHpContextType*)(NativePtr + __PropertyOffset_ActionType) = value;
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

	public unsafe int CurHp
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurHp);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurHp) = value;
		}
	}

	public unsafe int MaxHp
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxHp);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxHp) = value;
		}
	}

	public unsafe int Shield
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Shield);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Shield) = value;
		}
	}

	public unsafe EKSC_HeadUiType HeadUiType
	{
		get
		{
			return *(EKSC_HeadUiType*)(NativePtr + __PropertyOffset_HeadUiType);
		}
		set
		{
			*(EKSC_HeadUiType*)(NativePtr + __PropertyOffset_HeadUiType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_HeadHpContext", ref _ScriptStructPtr);
	}

	public FKSC_HeadHpContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_HeadHpContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_HeadHpContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_HeadHpContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_HeadHpContext(Pointer, MemoryOwner);
	}
}
