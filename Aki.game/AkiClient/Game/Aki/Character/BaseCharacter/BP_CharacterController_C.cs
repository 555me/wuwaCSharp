using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_CharacterController.BP_CharacterController_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CharacterController_C : __TsCharacterController_InheritProxy, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveUnPossess_FunctionParams
	{
		[FieldOffset(0)]
		public nint UnpossessedPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceivePossess_FunctionParams
	{
		[FieldOffset(0)]
		public nint PossessedPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected new ref struct __OnPressAnyKey_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected new ref struct __OnReleaseAnyKey_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_CharacterController.BP_CharacterController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_当前操作角色;

	internal static int __PropertyOffset_GmIsOpen;

	internal static int __PropertyOffset_KuroCheatManager;

	private static nint __ReceiveUnPossess_NativeFunctionPtr;

	private static nint __ReceivePossess_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __OnPressAnyKey_NativeFunctionPtr;

	private static nint __OnReleaseAnyKey_NativeFunctionPtr;

	public unsafe TsBaseCharacter? 当前操作角色
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_当前操作角色));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_当前操作角色), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool GmIsOpen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GmIsOpen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GmIsOpen) = value;
		}
	}

	public unsafe BP_KuroCheatManager_C? KuroCheatManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_KuroCheatManager_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroCheatManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroCheatManager), (IUnrealUObject)(object)value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_CharacterController.BP_CharacterController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CharacterController_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CharacterController_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveUnPossess(APawn? UnpossessedPawn)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveUnPossess_FunctionParams* ptr = (__ReceiveUnPossess_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveUnPossess_NativeFunctionPtr), (void*)ptr, 1);
		ptr->UnpossessedPawn = ((UnpossessedPawn != null) ? ((UnrealObject)UnpossessedPawn).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveUnPossess_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe override void ReceiveUnPossess_Implementation(APawn? UnpossessedPawn)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveUnPossess_FunctionParams* ptr = (__ReceiveUnPossess_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveUnPossess_NativeFunctionPtr), (void*)ptr, 1);
		ptr->UnpossessedPawn = ((UnpossessedPawn != null) ? ((UnrealObject)UnpossessedPawn).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveUnPossess_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceivePossess(APawn? PossessedPawn)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceivePossess_FunctionParams* ptr = (__ReceivePossess_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceivePossess_NativeFunctionPtr), (void*)ptr, 1);
		ptr->PossessedPawn = ((PossessedPawn != null) ? ((UnrealObject)PossessedPawn).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceivePossess_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe override void ReceivePossess_Implementation(APawn? PossessedPawn)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceivePossess_FunctionParams* ptr = (__ReceivePossess_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceivePossess_NativeFunctionPtr), (void*)ptr, 1);
		ptr->PossessedPawn = ((PossessedPawn != null) ? ((UnrealObject)PossessedPawn).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceivePossess_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnPressAnyKey(FKey? key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnPressAnyKey_FunctionParams* ptr = (__OnPressAnyKey_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnPressAnyKey_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), ((UnrealObject)key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnPressAnyKey_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnPressAnyKey_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void OnReleaseAnyKey(FKey? key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnReleaseAnyKey_FunctionParams* ptr = (__OnReleaseAnyKey_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnReleaseAnyKey_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), ((UnrealObject)key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnReleaseAnyKey_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnReleaseAnyKey_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected BP_CharacterController_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
