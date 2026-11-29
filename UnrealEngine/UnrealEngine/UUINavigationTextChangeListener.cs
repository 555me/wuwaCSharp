using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UINavigationTextChangeListener")]
[UnrealStructLayout(280, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 280)]
public class UUINavigationTextChangeListener : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnNotifyTextChangeBP_FunctionParams
	{
		[FieldOffset(0)]
		public FString NotifyText;
	}

	public new const string __ObjectPath = "/Script/LGUI.UINavigationTextChangeListener";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TextActor;

	public unsafe AActor? TextActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_TextActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TextActor), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUINavigationTextChangeListener()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUINavigationTextChangeListener(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe virtual void OnNotifyTextChangeBP(string NotifyText)
	{
		FString NotifyText2 = FString.AllocTemp(NotifyText);
		__OnNotifyTextChangeBP_Internal(NativePtr, in NotifyText2);
		FString.NativeDestruct(&NotifyText2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNotifyTextChangeBP_Internal(nint @this, in FString NotifyText);

	static UUINavigationTextChangeListener()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UINavigationTextChangeListener");
	}

	protected UUINavigationTextChangeListener(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
