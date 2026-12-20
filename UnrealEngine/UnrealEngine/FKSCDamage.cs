#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSCDamage")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FKSCDamage : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSCDamage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DamageID;

	internal static int __PropertyOffset_Knocked;

	internal static int __PropertyOffset_CalculateType;

	internal static int __PropertyOffset_Element;

	internal static int __PropertyOffset_Amplify;

	internal static int __PropertyOffset_RelatedProperty;

	internal static int __PropertyOffset_RelatedInfos;

	private TArray<FKSCDamageRelated>? _RelatedInfos;

	internal static int __PropertyOffset_BaseValue;

	internal static int __PropertyOffset_CritAttrType;

	public unsafe int DamageID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DamageID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DamageID) = value;
		}
	}

	public unsafe bool Knocked
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Knocked);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Knocked) = value;
		}
	}

	public unsafe EKSC_CalculateType CalculateType
	{
		get
		{
			return *(EKSC_CalculateType*)(NativePtr + __PropertyOffset_CalculateType);
		}
		set
		{
			*(EKSC_CalculateType*)(NativePtr + __PropertyOffset_CalculateType) = value;
		}
	}

	public unsafe EKSC_Element Element
	{
		get
		{
			return *(EKSC_Element*)(NativePtr + __PropertyOffset_Element);
		}
		set
		{
			*(EKSC_Element*)(NativePtr + __PropertyOffset_Element) = value;
		}
	}

	public unsafe float Amplify
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Amplify);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Amplify) = value;
		}
	}

	public unsafe EKSC_AttrType RelatedProperty
	{
		get
		{
			return *(EKSC_AttrType*)(NativePtr + __PropertyOffset_RelatedProperty);
		}
		set
		{
			*(EKSC_AttrType*)(NativePtr + __PropertyOffset_RelatedProperty) = value;
		}
	}

	public TArray<FKSCDamageRelated> RelatedInfos
	{
		get
		{
			FastCheckIsValid();
			return _RelatedInfos ?? (_RelatedInfos = new TArray<FKSCDamageRelated>(NativePtr + __PropertyOffset_RelatedInfos, MemoryOwner ?? this));
		}
		set
		{
			RelatedInfos.CopyAssign(value);
		}
	}

	public unsafe float BaseValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BaseValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BaseValue) = value;
		}
	}

	public unsafe EKSC_AttrType CritAttrType
	{
		get
		{
			return *(EKSC_AttrType*)(NativePtr + __PropertyOffset_CritAttrType);
		}
		set
		{
			*(EKSC_AttrType*)(NativePtr + __PropertyOffset_CritAttrType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSCDamage", ref _ScriptStructPtr);
	}

	public FKSCDamage()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSCDamage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSCDamage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSCDamage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSCDamage(Pointer, MemoryOwner);
	}
}
