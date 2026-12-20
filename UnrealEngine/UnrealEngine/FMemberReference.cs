using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MemberReference")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FMemberReference : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.MemberReference";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MemberParent;

	internal static int __PropertyOffset_MemberScope;

	internal static int __PropertyOffset_MemberName;

	internal static int __PropertyOffset_MemberGuid;

	internal static int __PropertyOffset_bSelfContext;

	internal static int __PropertyOffset_bWasDeprecated;

	public unsafe UObject? MemberParent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_MemberParent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MemberParent), value);
		}
	}

	public unsafe string MemberScope
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MemberScope));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MemberScope), value);
		}
	}

	public unsafe FName MemberName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MemberName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MemberName) = value;
		}
	}

	public unsafe FGuid MemberGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_MemberGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_MemberGuid) = value;
		}
	}

	public unsafe bool bSelfContext
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSelfContext);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSelfContext) = value;
		}
	}

	public unsafe bool bWasDeprecated
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWasDeprecated);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWasDeprecated) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.MemberReference", ref _ScriptStructPtr);
	}

	public FMemberReference()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMemberReference(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMemberReference(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMemberReference(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMemberReference(Pointer, MemoryOwner);
	}
}
