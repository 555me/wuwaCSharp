using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorOnInputTouchBeginSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FActorOnInputTouchBeginSignature_DelegateParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(8)]
		public nint TouchedActor;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorOnInputTouchBeginSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnInputTouchBegin;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorOnInputTouchBeginSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorOnInputTouchBeginSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<TEnumAsByte<ETouchIndex>, AActor>) ?? ((Action<TEnumAsByte<ETouchIndex>, AActor>)Delegate.CreateDelegate(typeof(Action<TEnumAsByte<ETouchIndex>, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<TEnumAsByte<ETouchIndex>, AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<TEnumAsByte<ETouchIndex>, AActor?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ETouchIndex FingerIndex, AActor? TouchedActor)
	{
		__FActorOnInputTouchBeginSignature_DelegateParams* ptr = (__FActorOnInputTouchBeginSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->FingerIndex = FingerIndex;
		ptr->TouchedActor = TouchedActor?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<TEnumAsByte<ETouchIndex>, AActor>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorOnInputTouchBeginSignature_DelegateParams*)__Parameters)->TouchedActor), arg1: ((__FActorOnInputTouchBeginSignature_DelegateParams*)__Parameters)->FingerIndex);
	}
}
