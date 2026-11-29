using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core;

[UnrealObjectPath("/Game/Aki/Core/BP_MainGameInstance.BP_MainGameInstance_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MainGameInstance_C : UGameInstance, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/BP_MainGameInstance.BP_MainGameInstance_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_场景加载通知器;

	internal static int __PropertyOffset_IsStartFromLaunch;

	private static nint __StartGame_NativeFunctionPtr;

	private static nint __Reboot_NativeFunctionPtr;

	private static nint __MountGamePak_NativeFunctionPtr;

	private static nint __MountLauncherPak_NativeFunctionPtr;

	private static nint __ReceiveInit_NativeFunctionPtr;

	public unsafe ULoadMapNotify? 场景加载通知器
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULoadMapNotify>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_场景加载通知器));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_场景加载通知器), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsStartFromLaunch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStartFromLaunch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStartFromLaunch) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/BP_MainGameInstance.BP_MainGameInstance_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MainGameInstance_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MainGameInstance_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void StartGame()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartGame_NativeFunctionPtr, (void*)null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void Reboot()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reboot_NativeFunctionPtr, (void*)null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void MountGamePak()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MountGamePak_NativeFunctionPtr, (void*)null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void MountLauncherPak()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MountLauncherPak_NativeFunctionPtr, (void*)null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe override void ReceiveInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveInit_NativeFunctionPtr, (void*)null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	protected unsafe virtual void ReceiveInit_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveInit_NativeFunctionPtr, (void*)null);
	}

	protected BP_MainGameInstance_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
