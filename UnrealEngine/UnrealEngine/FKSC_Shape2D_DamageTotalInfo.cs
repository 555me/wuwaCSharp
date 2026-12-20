using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_DamageTotalInfo")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FKSC_Shape2D_DamageTotalInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_DamageTotalInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SourceEntityId;

	internal static int __PropertyOffset_TargetEntityId;

	internal static int __PropertyOffset_DamageId;

	internal static int __PropertyOffset_DamageValue;

	public unsafe int SourceEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SourceEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SourceEntityId) = value;
		}
	}

	public unsafe int TargetEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TargetEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TargetEntityId) = value;
		}
	}

	public unsafe int DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DamageId) = value;
		}
	}

	public unsafe int DamageValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DamageValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DamageValue) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_Shape2D_DamageTotalInfo", ref _ScriptStructPtr);
	}

	public FKSC_Shape2D_DamageTotalInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_Shape2D_DamageTotalInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_Shape2D_DamageTotalInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_Shape2D_DamageTotalInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_Shape2D_DamageTotalInfo(Pointer, MemoryOwner);
	}
}
