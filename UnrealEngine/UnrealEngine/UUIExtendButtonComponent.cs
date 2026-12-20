using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendButtonComponent")]
[UnrealStructLayout(1696, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1696)]
public class UUIExtendButtonComponent : UUIButtonComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendButtonComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HelpGroupId;

	public unsafe int HelpGroupId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HelpGroupId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HelpGroupId) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendButtonComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendButtonComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetDelegateForHelpClick(in FLGUIDelegateForHelpClick? delegateObj)
	{
		__SetDelegateForHelpClick_Internal(delegateObj?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDelegateForHelpClick_Internal(nint delegateObj);

	static UUIExtendButtonComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendButtonComponent");
	}

	protected UUIExtendButtonComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
