#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.KuroGameBudgetSubSystem")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroGameBudgetSubSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetGamePaused_FunctionParams
	{
		[FieldOffset(0)]
		public bool bPaused;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnvInteractChange_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnableEnvInteract;
	}

	public new const string __ObjectPath = "/Script/KuroGameBudget.KuroGameBudgetSubSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ListenEnvInteractGameBudgets;

	private TArray<TWeakObjectPtr<UObject>>? _ListenEnvInteractGameBudgets;

	internal static int __PropertyOffset_ListenApplyWorldOffsetGameBudgets;

	private TArray<TWeakObjectPtr<UObject>>? _ListenApplyWorldOffsetGameBudgets;

	internal static int __PropertyOffset_TickWithPausedGameBudgets;

	private TArray<TWeakObjectPtr<UObject>>? _TickWithPausedGameBudgets;

	internal static int __PropertyOffset_OnceTickWithPausedGameBudgets;

	private TArray<TWeakObjectPtr<UObject>>? _OnceTickWithPausedGameBudgets;

	private static nint __SetGamePaused_NativeFunctionPtr;

	private static nint __SetEnvInteractChange_NativeFunctionPtr;

	public TArray<TWeakObjectPtr<UObject>> ListenEnvInteractGameBudgets
	{
		get
		{
			FastCheckIsValid();
			return _ListenEnvInteractGameBudgets ?? (_ListenEnvInteractGameBudgets = new TArray<TWeakObjectPtr<UObject>>(NativePtr + __PropertyOffset_ListenEnvInteractGameBudgets, this));
		}
		set
		{
			ListenEnvInteractGameBudgets.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UObject>> ListenApplyWorldOffsetGameBudgets
	{
		get
		{
			FastCheckIsValid();
			return _ListenApplyWorldOffsetGameBudgets ?? (_ListenApplyWorldOffsetGameBudgets = new TArray<TWeakObjectPtr<UObject>>(NativePtr + __PropertyOffset_ListenApplyWorldOffsetGameBudgets, this));
		}
		set
		{
			ListenApplyWorldOffsetGameBudgets.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UObject>> TickWithPausedGameBudgets
	{
		get
		{
			FastCheckIsValid();
			return _TickWithPausedGameBudgets ?? (_TickWithPausedGameBudgets = new TArray<TWeakObjectPtr<UObject>>(NativePtr + __PropertyOffset_TickWithPausedGameBudgets, this));
		}
		set
		{
			TickWithPausedGameBudgets.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UObject>> OnceTickWithPausedGameBudgets
	{
		get
		{
			FastCheckIsValid();
			return _OnceTickWithPausedGameBudgets ?? (_OnceTickWithPausedGameBudgets = new TArray<TWeakObjectPtr<UObject>>(NativePtr + __PropertyOffset_OnceTickWithPausedGameBudgets, this));
		}
		set
		{
			OnceTickWithPausedGameBudgets.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGameBudgetSubSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGameBudgetSubSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetGamePaused(bool bPaused)
	{
		__SetGamePaused_FunctionParams* ptr = (__SetGamePaused_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGamePaused_NativeFunctionPtr, ptr);
		ptr->bPaused = bPaused;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetGamePaused_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnvInteractChange(bool bEnableEnvInteract)
	{
		__SetEnvInteractChange_FunctionParams* ptr = (__SetEnvInteractChange_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnvInteractChange_NativeFunctionPtr, ptr);
		ptr->bEnableEnvInteract = bEnableEnvInteract;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnvInteractChange_NativeFunctionPtr, ptr);
	}

	static UKuroGameBudgetSubSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameBudget.KuroGameBudgetSubSystem");
	}

	protected UKuroGameBudgetSubSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
