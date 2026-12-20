using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;

[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_BaseMechaPart.ABP_BaseMechaPart_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseMechaPart_C : UKuroAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetExtraFollowOwner_FunctionParams
	{
		[FieldOffset(0)]
		public nint Owner;

		[FieldOffset(8)]
		public bool UseAllAnims;
	}

	public const string __ObjectPath = "/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_BaseMechaPart.ABP_BaseMechaPart_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bFollowOwner;

	internal static int __PropertyOffset_bUseAllAnims;

	private static nint __SetExtraFollowOwner_NativeFunctionPtr;

	public unsafe bool bFollowOwner
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowOwner);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowOwner) = value;
		}
	}

	public unsafe bool bUseAllAnims
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseAllAnims);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseAllAnims) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_BaseMechaPart.ABP_BaseMechaPart_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseMechaPart_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseMechaPart_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetExtraFollowOwner(UAnimInstance? Owner, bool UseAllAnims)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetExtraFollowOwner_FunctionParams* ptr = (__SetExtraFollowOwner_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetExtraFollowOwner_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Owner = ((Owner != null) ? ((UnrealObject)Owner).NativePtr : IntPtr.Zero);
		ptr->UseAllAnims = UseAllAnims;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetExtraFollowOwner_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_BaseMechaPart_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
