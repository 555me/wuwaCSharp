using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnBulletCameraShake : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnBulletCameraShake_DelegateParams
	{
		[FieldOffset(0)]
		public FString ShakePath;
	}

	public const string __ObjectPath = "/Script/KuroBulletCore.BulletWorld:OnBulletCameraShake__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UBulletWorld.__OnBulletCameraShake__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UBulletWorld.__OnBulletCameraShake__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroBulletCore.BulletWorld:OnBulletCameraShake__DelegateSignature");
		}
		return UBulletWorld.__OnBulletCameraShake__DelegateSignature_NativeFunctionPtr;
	}

	public FOnBulletCameraShake()
	{
	}

	public FOnBulletCameraShake(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnBulletCameraShake(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<string>) ?? ((Action<string>)Delegate.CreateDelegate(typeof(Action<string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(string ShakePath)
	{
		__FOnBulletCameraShake_DelegateParams* ptr = (__FOnBulletCameraShake_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->ShakePath, ShakePath);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(UBulletWorld.__OnBulletCameraShake__DelegateSignature_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string> obj = (target as Action<string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string obj2 = FString.ToString(&((__FOnBulletCameraShake_DelegateParams*)__Parameters)->ShakePath);
		obj(obj2);
	}
}
