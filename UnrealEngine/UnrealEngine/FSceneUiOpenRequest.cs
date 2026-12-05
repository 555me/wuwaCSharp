using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSceneUiOpenRequest : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FSceneUiOpenRequest_DelegateParams
	{
		[FieldOffset(0)]
		public nint Anchor;

		[FieldOffset(8)]
		public FString ViewName;

		[FieldOffset(24)]
		public FString Param;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSceneUI.SceneUiOpenRequest__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSceneUI.SceneUiOpenRequest__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSceneUiOpenRequest()
	{
	}

	public FSceneUiOpenRequest(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSceneUiOpenRequest(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ASceneUiAnchorActor, string, string>) ?? ((Action<ASceneUiAnchorActor, string, string>)Delegate.CreateDelegate(typeof(Action<ASceneUiAnchorActor, string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ASceneUiAnchorActor?, string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ASceneUiAnchorActor?, string, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ASceneUiAnchorActor? Anchor, string ViewName, string Param)
	{
		__FSceneUiOpenRequest_DelegateParams* ptr = (__FSceneUiOpenRequest_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Anchor = Anchor?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->ViewName, ViewName);
		FString.CopyFrom(&ptr->Param, Param);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ASceneUiAnchorActor, string, string> obj = (target as Action<ASceneUiAnchorActor, string, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		ASceneUiAnchorActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASceneUiAnchorActor>(((__FSceneUiOpenRequest_DelegateParams*)__Parameters)->Anchor);
		string arg = FString.ToString(&((__FSceneUiOpenRequest_DelegateParams*)__Parameters)->ViewName);
		string arg2 = FString.ToString(&((__FSceneUiOpenRequest_DelegateParams*)__Parameters)->Param);
		obj(orCreateUObjectByNativePointer, arg, arg2);
	}
}
