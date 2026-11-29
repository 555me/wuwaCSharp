using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxAchievementsReceived : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnXboxAchievementsReceived_ScriptDelegate(bool bSuccess, in TArray<FXboxAchievementInfo>? Achievements);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnXboxAchievementsReceived_DelegateParams
	{
		[FieldOffset(0)]
		public bool bSuccess;

		[FieldOffset(8)]
		public byte Achievements;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxAchievementsReceived__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxAchievementsReceived__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxAchievementsReceived()
	{
	}

	public FOnXboxAchievementsReceived(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxAchievementsReceived(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnXboxAchievementsReceived_ScriptDelegate) ?? ((FOnXboxAchievementsReceived_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnXboxAchievementsReceived_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnXboxAchievementsReceived_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool bSuccess, in TArray<FXboxAchievementInfo>? Achievements)
	{
		__FOnXboxAchievementsReceived_DelegateParams* ptr = (__FOnXboxAchievementsReceived_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bSuccess = bSuccess;
		TArray<FXboxAchievementInfo>? obj = Achievements;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Achievements));
		}
		ExecuteInternal(ptr);
		Achievements?.MoveAssign((nint)(&ptr->Achievements));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnXboxAchievementsReceived_ScriptDelegate obj = (target as FOnXboxAchievementsReceived_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FXboxAchievementInfo> Achievements = new TArray<FXboxAchievementInfo>((nint)(&((__FOnXboxAchievementsReceived_DelegateParams*)__Parameters)->Achievements), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnXboxAchievementsReceived_DelegateParams*)__Parameters)->bSuccess, in Achievements);
		Achievements?.CopyTo((nint)(&((__FOnXboxAchievementsReceived_DelegateParams*)__Parameters)->Achievements));
	}
}
