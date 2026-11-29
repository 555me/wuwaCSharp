using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroInputDelegateLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroInputDelegateLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroInputDelegateLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroInputDelegateLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroInputDelegateLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void RegisterTouchBinding(EInputEvent KeyEvent, AActor? Actor, in FTouchBindingDelegate? InDelegate)
	{
		__RegisterTouchBinding_Internal(KeyEvent, Actor?.NativePtr ?? IntPtr.Zero, InDelegate?.NativePtr ?? 0);
	}

	public static void RegisterKeyBinding(FInputChord? Chord, EInputEvent KeyEvent, AActor? Actor, in FKeyBindingDelegate? InDelegate)
	{
		__RegisterKeyBinding_Internal((Chord ?? new FInputChord()).NativePtr, KeyEvent, Actor?.NativePtr ?? IntPtr.Zero, InDelegate?.NativePtr ?? 0);
	}

	public static void RegisterAxisBinding(FName AxisName, AActor? Actor, in FAxisBindingDelegate? InDelegate)
	{
		__RegisterAxisBinding_Internal(AxisName, Actor?.NativePtr ?? IntPtr.Zero, InDelegate?.NativePtr ?? 0);
	}

	public static void RegisterActionBinding(FName ActionName, EInputEvent KeyEvent, AActor? Actor, in FActionBindingDelegate? InDelegate)
	{
		__RegisterActionBinding_Internal(ActionName, KeyEvent, Actor?.NativePtr ?? IntPtr.Zero, InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitializeEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyEnvironment();

	public static void ClearTouchBinding(AActor? Actor)
	{
		__ClearTouchBinding_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearKeyBinding(AActor? Actor)
	{
		__ClearKeyBinding_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearInputBinding(AActor? Actor)
	{
		__ClearInputBinding_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearAxisBinding(AActor? Actor)
	{
		__ClearAxisBinding_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearActionBinding(AActor? Actor)
	{
		__ClearActionBinding_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterTouchBinding_Internal(TEnumAsByte<EInputEvent> KeyEvent, nint Actor, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterKeyBinding_Internal(nint Chord, TEnumAsByte<EInputEvent> KeyEvent, nint Actor, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterAxisBinding_Internal(FName AxisName, nint Actor, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterActionBinding_Internal(FName ActionName, TEnumAsByte<EInputEvent> KeyEvent, nint Actor, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTouchBinding_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKeyBinding_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearInputBinding_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAxisBinding_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearActionBinding_Internal(nint Actor);

	static UKuroInputDelegateLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroInputDelegateLibrary");
	}

	protected UKuroInputDelegateLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
