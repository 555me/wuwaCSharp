using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FUnLoadStreamLevelDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FUnLoadStreamLevelDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int LinkId;

		[FieldOffset(4)]
		public FName LevelName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.UnLoadStreamLevelDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.UnLoadStreamLevelDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FUnLoadStreamLevelDelegate()
	{
	}

	public FUnLoadStreamLevelDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FUnLoadStreamLevelDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, FName>) ?? ((Action<int, FName>)Delegate.CreateDelegate(typeof(Action<int, FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int LinkId, in FName LevelName)
	{
		__FUnLoadStreamLevelDelegate_DelegateParams* ptr = (__FUnLoadStreamLevelDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->LinkId = LinkId;
		ptr->LevelName = LevelName;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, FName>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FUnLoadStreamLevelDelegate_DelegateParams*)__Parameters)->LinkId, ((__FUnLoadStreamLevelDelegate_DelegateParams*)__Parameters)->LevelName);
	}
}
