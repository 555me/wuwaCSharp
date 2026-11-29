using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/ReactUMG.UMGManager")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UUMGManager : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SynchronizeWidgetProperties_FunctionParams
	{
		[FieldOffset(0)]
		public nint Widget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SynchronizeSlotProperties_FunctionParams
	{
		[FieldOffset(0)]
		public nint Slot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CreateWidget_FunctionParams
	{
		[FieldOffset(0)]
		public nint World;

		[FieldOffset(8)]
		public UClassStackOnlyPtr Class;

		[FieldOffset(16)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/ReactUMG.UMGManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SynchronizeWidgetProperties_NativeFunctionPtr;

	private static nint __SynchronizeSlotProperties_NativeFunctionPtr;

	private static nint __CreateWidget_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUMGManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUMGManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SynchronizeWidgetProperties(UWidget? Widget)
	{
		__SynchronizeWidgetProperties_FunctionParams* ptr = (__SynchronizeWidgetProperties_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SynchronizeWidgetProperties_NativeFunctionPtr, ptr);
		ptr->Widget = Widget?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SynchronizeWidgetProperties_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SynchronizeSlotProperties(UPanelSlot? Slot)
	{
		__SynchronizeSlotProperties_FunctionParams* ptr = (__SynchronizeSlotProperties_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SynchronizeSlotProperties_NativeFunctionPtr, ptr);
		ptr->Slot = Slot?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SynchronizeSlotProperties_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static UUserWidget? CreateWidget(UWorld? World, UClassStackOnlyPtr Class)
	{
		__CreateWidget_FunctionParams* ptr = (__CreateWidget_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateWidget_NativeFunctionPtr, ptr);
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		ptr->Class = Class;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateWidget_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUserWidget>(ptr->__Result);
	}

	static UUMGManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/ReactUMG.UMGManager");
	}

	protected UUMGManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
