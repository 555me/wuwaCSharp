using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroUiSceneInVisibleCompleteDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FKuroUiSceneInVisibleCompleteDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString ScenePath;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInVisibleCompleteDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInVisibleCompleteDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroUiSceneInVisibleCompleteDelegate()
	{
	}

	public FKuroUiSceneInVisibleCompleteDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroUiSceneInVisibleCompleteDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string>) ?? ((Action<string>)Delegate.CreateDelegate(typeof(Action<string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string ScenePath)
	{
		__FKuroUiSceneInVisibleCompleteDelegate_DelegateParams* ptr = (__FKuroUiSceneInVisibleCompleteDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->ScenePath, ScenePath);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string> obj = (target as Action<string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string obj2 = FString.ToString(&((__FKuroUiSceneInVisibleCompleteDelegate_DelegateParams*)__Parameters)->ScenePath);
		obj(obj2);
	}
}
