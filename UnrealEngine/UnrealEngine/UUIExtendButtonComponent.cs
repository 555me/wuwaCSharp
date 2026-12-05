using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendButtonComponent")]
[UnrealStructLayout(1688, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1688)]
public class UUIExtendButtonComponent : UUIButtonComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetDelegateForHelpClick_FunctionParams
	{
		[FieldOffset(0)]
		public byte delegateObj;
	}

	public new const string __ObjectPath = "/Script/LGUI.UIExtendButtonComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HelpGroupId;

	private static nint __SetDelegateForHelpClick_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SetDelegateForHelpClick(in FLGUIDelegateForHelpClick? delegateObj)
	{
		__SetDelegateForHelpClick_FunctionParams* ptr = (__SetDelegateForHelpClick_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetDelegateForHelpClick_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->delegateObj), delegateObj?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetDelegateForHelpClick_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetDelegateForHelpClick_NativeFunctionPtr, ptr);
	}

	static UUIExtendButtonComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendButtonComponent");
	}

	protected UUIExtendButtonComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
