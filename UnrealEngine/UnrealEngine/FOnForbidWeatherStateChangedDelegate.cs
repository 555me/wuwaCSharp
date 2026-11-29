using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnForbidWeatherStateChangedDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FOnForbidWeatherStateChangedDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool InForbidWeather;
	}

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI:OnForbidWeatherStateChangedDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (AKuroGlobalGI.__OnForbidWeatherStateChangedDelegate__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			AKuroGlobalGI.__OnForbidWeatherStateChangedDelegate__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI:OnForbidWeatherStateChangedDelegate__DelegateSignature");
		}
		return AKuroGlobalGI.__OnForbidWeatherStateChangedDelegate__DelegateSignature_NativeFunctionPtr;
	}

	public FOnForbidWeatherStateChangedDelegate()
	{
	}

	public FOnForbidWeatherStateChangedDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnForbidWeatherStateChangedDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool>) ?? ((Action<bool>)Delegate.CreateDelegate(typeof(Action<bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool InForbidWeather)
	{
		__FOnForbidWeatherStateChangedDelegate_DelegateParams* ptr = (__FOnForbidWeatherStateChangedDelegate_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->InForbidWeather = InForbidWeather;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnForbidWeatherStateChangedDelegate_DelegateParams*)__Parameters)->InForbidWeather);
	}
}
