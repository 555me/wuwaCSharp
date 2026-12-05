using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLoadStreamLevelDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLoadStreamLevelDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int LinkId;

		[FieldOffset(4)]
		public FName LevelName;

		[FieldOffset(16)]
		public nint StreamingLevel;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.LoadStreamLevelDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.LoadStreamLevelDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLoadStreamLevelDelegate()
	{
	}

	public FLoadStreamLevelDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLoadStreamLevelDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, FName, ULevelStreaming>) ?? ((Action<int, FName, ULevelStreaming>)Delegate.CreateDelegate(typeof(Action<int, FName, ULevelStreaming>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, FName, ULevelStreaming?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int LinkId, in FName LevelName, ULevelStreaming? StreamingLevel)
	{
		__FLoadStreamLevelDelegate_DelegateParams* ptr = (__FLoadStreamLevelDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->LinkId = LinkId;
		ptr->LevelName = LevelName;
		ptr->StreamingLevel = StreamingLevel?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, FName, ULevelStreaming>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreaming>(((__FLoadStreamLevelDelegate_DelegateParams*)__Parameters)->StreamingLevel), arg1: ((__FLoadStreamLevelDelegate_DelegateParams*)__Parameters)->LinkId, arg2: ((__FLoadStreamLevelDelegate_DelegateParams*)__Parameters)->LevelName);
	}
}
