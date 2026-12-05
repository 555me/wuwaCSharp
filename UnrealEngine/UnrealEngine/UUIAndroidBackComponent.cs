using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIAndroidBackComponent")]
[UnrealStructLayout(280, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 280)]
public class UUIAndroidBackComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIAndroidBackComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ClickPivot;

	public unsafe FVector2D ClickPivot
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ClickPivot);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ClickPivot) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIAndroidBackComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIAndroidBackComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UUIAndroidBackComponent? GetTopActiveAndroidBack()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIAndroidBackComponent>(__GetTopActiveAndroidBack_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetActiveAndroidBackComponentSize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearAndroidBackComponent();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTopActiveAndroidBack_Internal();

	static UUIAndroidBackComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIAndroidBackComponent");
	}

	protected UUIAndroidBackComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
