using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSCDamageRelated")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FKSCDamageRelated : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSCDamageRelated";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Amplify;

	internal static int __PropertyOffset_RelatedProperty;

	internal static int __PropertyOffset_MainDamageType;

	internal static int __PropertyOffset_SubDamageType;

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

	public unsafe EKSC_AttrType MainDamageType
	{
		get
		{
			return *(EKSC_AttrType*)(NativePtr + __PropertyOffset_MainDamageType);
		}
		set
		{
			*(EKSC_AttrType*)(NativePtr + __PropertyOffset_MainDamageType) = value;
		}
	}

	public unsafe EKSC_AttrType SubDamageType
	{
		get
		{
			return *(EKSC_AttrType*)(NativePtr + __PropertyOffset_SubDamageType);
		}
		set
		{
			*(EKSC_AttrType*)(NativePtr + __PropertyOffset_SubDamageType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSCDamageRelated", ref _ScriptStructPtr);
	}

	public FKSCDamageRelated()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSCDamageRelated(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSCDamageRelated(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSCDamageRelated(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSCDamageRelated(Pointer, MemoryOwner);
	}
}
