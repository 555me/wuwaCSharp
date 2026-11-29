using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FCloudGameOnChangeResolutionDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FCloudGameOnChangeResolutionDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroCloudGame.CloudGameOnChangeResolutionDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroCloudGame.CloudGameOnChangeResolutionDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FCloudGameOnChangeResolutionDelegate()
	{
	}

	public FCloudGameOnChangeResolutionDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCloudGameOnChangeResolutionDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, int>) ?? ((Action<int, int>)Delegate.CreateDelegate(typeof(Action<int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int Width, int Height)
	{
		__FCloudGameOnChangeResolutionDelegate_DelegateParams* ptr = (__FCloudGameOnChangeResolutionDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FCloudGameOnChangeResolutionDelegate_DelegateParams*)__Parameters)->Width, ((__FCloudGameOnChangeResolutionDelegate_DelegateParams*)__Parameters)->Height);
	}
}
