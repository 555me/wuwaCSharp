using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroScene.KuroAttachGroupActor")]
[UnrealStructLayout(1152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1152)]
public class AKuroAttachGroupActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroScene.KuroAttachGroupActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bRecursiveDescendants;

	internal static int __PropertyOffset_bManageCollision;

	internal static int __PropertyOffset_bIsGroupHidden;

	public unsafe bool bRecursiveDescendants
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRecursiveDescendants);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRecursiveDescendants) = value;
		}
	}

	public unsafe bool bManageCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bManageCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bManageCollision) = value;
		}
	}

	public unsafe bool bIsGroupHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsGroupHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsGroupHidden) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroAttachGroupActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroAttachGroupActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ShowGroup()
	{
		__ShowGroup_Internal(NativePtr);
	}

	public void SetGroupHidden(bool bInHidden)
	{
		__SetGroupHidden_Internal(NativePtr, bInHidden);
	}

	public virtual void OnGroupShown()
	{
		__OnGroupShown_Internal(NativePtr);
	}

	public virtual void OnGroupHidden()
	{
		__OnGroupHidden_Internal(NativePtr);
	}

	public void HideGroup()
	{
		__HideGroup_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowGroup_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupHidden_Internal(nint @this, bool bInHidden);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnGroupShown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnGroupHidden_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HideGroup_Internal(nint @this);

	static AKuroAttachGroupActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroScene.KuroAttachGroupActor");
	}

	protected AKuroAttachGroupActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
