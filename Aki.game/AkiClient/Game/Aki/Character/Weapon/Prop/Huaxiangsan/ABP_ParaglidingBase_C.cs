using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Weapon.Prop.Huaxiangsan;

[UnrealObjectPath("/Game/Aki/Character/Weapon/Prop/Huaxiangsan/ABP_ParaglidingBase.ABP_ParaglidingBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_ParaglidingBase_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDash_FunctionParams
	{
		[FieldOffset(0)]
		public bool Dash;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetHover_FunctionParams
	{
		[FieldOffset(0)]
		public bool Hover;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetOpenParagliding_FunctionParams
	{
		[FieldOffset(0)]
		public bool bOpen;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SyncAnim_FunctionParams
	{
		[FieldOffset(0)]
		public nint Other;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Weapon/Prop/Huaxiangsan/ABP_ParaglidingBase.ABP_ParaglidingBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_开伞;

	internal static int __PropertyOffset_消散特效;

	internal static int __PropertyOffset_滑翔滞空;

	internal static int __PropertyOffset_滑翔上升;

	internal static int __PropertyOffset_滑翔混合当前值;

	internal static int __PropertyOffset_滑翔混合目标值;

	internal static int __PropertyOffset_滑翔混合插值值速度;

	internal static int __PropertyOffset_滑翔伞修正偏移;

	private static nint __SetDash_NativeFunctionPtr;

	private static nint __SetHover_NativeFunctionPtr;

	private static nint __SetOpenParagliding_NativeFunctionPtr;

	private static nint __SyncAnim_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	public unsafe TsBaseCharacter? 角色蓝图
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 开伞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开伞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开伞) = value;
		}
	}

	public unsafe EffectModelGroup? 消散特效
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectModelGroup>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_消散特效));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_消散特效), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 滑翔滞空
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔滞空);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔滞空) = value;
		}
	}

	public unsafe bool 滑翔上升
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔上升);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔上升) = value;
		}
	}

	public unsafe float 滑翔混合当前值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合当前值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合当前值) = value;
		}
	}

	public unsafe float 滑翔混合目标值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合目标值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合目标值) = value;
		}
	}

	public unsafe float 滑翔混合插值值速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合插值值速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔混合插值值速度) = value;
		}
	}

	public unsafe FVector 滑翔伞修正偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔伞修正偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑翔伞修正偏移), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Weapon/Prop/Huaxiangsan/ABP_ParaglidingBase.ABP_ParaglidingBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_ParaglidingBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_ParaglidingBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetDash(bool Dash)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetDash_FunctionParams* ptr = (__SetDash_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDash_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Dash = Dash;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetDash_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetHover(bool Hover)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHover_FunctionParams* ptr = (__SetHover_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetHover_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Hover = Hover;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetHover_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOpenParagliding(bool bOpen)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetOpenParagliding_FunctionParams* ptr = (__SetOpenParagliding_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetOpenParagliding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bOpen = bOpen;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOpenParagliding_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncAnim(ABP_ParaglidingBase_C? Other)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncAnim_FunctionParams* ptr = (__SyncAnim_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncAnim_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Other = ((Other != null) ? ((UnrealObject)Other).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncAnim_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintInitializeAnimation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintInitializeAnimation_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_ParaglidingBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
