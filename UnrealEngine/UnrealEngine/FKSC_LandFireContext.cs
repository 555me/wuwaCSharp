#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_LandFireContext")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FKSC_LandFireContext : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_LandFireContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ClearCell;

	internal static int __PropertyOffset_SpawnerEntityId;

	internal static int __PropertyOffset_EffectRange;

	internal static int __PropertyOffset_FireNum;

	internal static int __PropertyOffset_Params;

	private TMap<EKSC_AttrType, int>? _Params;

	public unsafe bool ClearCell
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ClearCell);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ClearCell) = value;
		}
	}

	public unsafe int SpawnerEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpawnerEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpawnerEntityId) = value;
		}
	}

	public unsafe int EffectRange
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EffectRange);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EffectRange) = value;
		}
	}

	public unsafe int FireNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FireNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FireNum) = value;
		}
	}

	public TMap<EKSC_AttrType, int> Params
	{
		get
		{
			FastCheckIsValid();
			return _Params ?? (_Params = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_Params, MemoryOwner ?? this));
		}
		set
		{
			Params.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_LandFireContext", ref _ScriptStructPtr);
	}

	public FKSC_LandFireContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_LandFireContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_LandFireContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_LandFireContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_LandFireContext(Pointer, MemoryOwner);
	}
}
