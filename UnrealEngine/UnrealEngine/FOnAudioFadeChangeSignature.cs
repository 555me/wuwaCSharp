using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnAudioFadeChangeSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnAudioFadeChangeSignature_DelegateParams
	{
		[FieldOffset(0)]
		public bool bFadeOut;

		[FieldOffset(4)]
		public float FadeTime;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnAudioFadeChangeSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnAudioFadeChangeSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnAudioFadeChangeSignature()
	{
	}

	public FOnAudioFadeChangeSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnAudioFadeChangeSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, float>) ?? ((Action<bool, float>)Delegate.CreateDelegate(typeof(Action<bool, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, float> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bFadeOut, float FadeTime)
	{
		__FOnAudioFadeChangeSignature_DelegateParams* ptr = (__FOnAudioFadeChangeSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bFadeOut = bFadeOut;
		ptr->FadeTime = FadeTime;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnAudioFadeChangeSignature_DelegateParams*)__Parameters)->bFadeOut, ((__FOnAudioFadeChangeSignature_DelegateParams*)__Parameters)->FadeTime);
	}
}
