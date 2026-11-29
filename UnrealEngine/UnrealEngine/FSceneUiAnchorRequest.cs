using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSceneUiAnchorRequest : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FSceneUiAnchorRequest_DelegateParams
	{
		[FieldOffset(0)]
		public nint Anchor;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSceneUI.SceneUiAnchorRequest__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSceneUI.SceneUiAnchorRequest__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSceneUiAnchorRequest()
	{
	}

	public FSceneUiAnchorRequest(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSceneUiAnchorRequest(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ASceneUiAnchorActor>) ?? ((Action<ASceneUiAnchorActor>)Delegate.CreateDelegate(typeof(Action<ASceneUiAnchorActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ASceneUiAnchorActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ASceneUiAnchorActor?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ASceneUiAnchorActor? Anchor)
	{
		__FSceneUiAnchorRequest_DelegateParams* ptr = (__FSceneUiAnchorRequest_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Anchor = Anchor?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ASceneUiAnchorActor> obj = (target as Action<ASceneUiAnchorActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		ASceneUiAnchorActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASceneUiAnchorActor>(((__FSceneUiAnchorRequest_DelegateParams*)__Parameters)->Anchor);
		obj(orCreateUObjectByNativePointer);
	}
}
