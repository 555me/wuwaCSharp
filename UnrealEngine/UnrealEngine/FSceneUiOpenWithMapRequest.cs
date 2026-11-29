using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSceneUiOpenWithMapRequest : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FSceneUiOpenWithMapRequest_DelegateParams
	{
		[FieldOffset(0)]
		public nint Anchor;

		[FieldOffset(8)]
		public FString ViewName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSceneUI.SceneUiOpenWithMapRequest__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSceneUI.SceneUiOpenWithMapRequest__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSceneUiOpenWithMapRequest()
	{
	}

	public FSceneUiOpenWithMapRequest(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSceneUiOpenWithMapRequest(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ASceneUiAnchorActor, string>) ?? ((Action<ASceneUiAnchorActor, string>)Delegate.CreateDelegate(typeof(Action<ASceneUiAnchorActor, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ASceneUiAnchorActor?, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ASceneUiAnchorActor?, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ASceneUiAnchorActor? Anchor, string ViewName)
	{
		__FSceneUiOpenWithMapRequest_DelegateParams* ptr = (__FSceneUiOpenWithMapRequest_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Anchor = Anchor?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->ViewName, ViewName);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ASceneUiAnchorActor, string> obj = (target as Action<ASceneUiAnchorActor, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		ASceneUiAnchorActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASceneUiAnchorActor>(((__FSceneUiOpenWithMapRequest_DelegateParams*)__Parameters)->Anchor);
		string arg = FString.ToString(&((__FSceneUiOpenWithMapRequest_DelegateParams*)__Parameters)->ViewName);
		obj(orCreateUObjectByNativePointer, arg);
	}
}
