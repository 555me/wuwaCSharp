using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor.Component;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/Component/BP_KuroMotorcycleFreezeWaterComponent.BP_KuroMotorcycleFreezeWaterComponent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroMotorcycleFreezeWaterComponent_C : UKuroWaterInteractionComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __HandleWaterDetectedTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public float WaterSurface;

		[FieldOffset(8)]
		public FVectorDouble Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/Component/BP_KuroMotorcycleFreezeWaterComponent.BP_KuroMotorcycleFreezeWaterComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RT_PosA;

	internal static int __PropertyOffset_RT_PosB;

	internal static int __PropertyOffset_M_DrawRT;

	internal static int __PropertyOffset_MID_StampPos;

	internal static int __PropertyOffset_MID_UpdatePos;

	internal static int __PropertyOffset_MID_Ice;

	internal static int __PropertyOffset_Clear_Color;

	internal static int __PropertyOffset_InteractionSize;

	internal static int __PropertyOffset_Attenuation;

	internal static int __PropertyOffset_PixelPos_Curr;

	internal static int __PropertyOffset_PixelPos_Prev;

	internal static int __PropertyOffset_DetectingWater;

	internal static int __PropertyOffset_Config;

	internal static int __PropertyOffset_M_Ice;

	internal static int __PropertyOffset_PixelPos_Offset;

	private static nint __ClearRT_NativeFunctionPtr;

	private static nint __CreateMID_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __HandleWaterDetectedStart_NativeFunctionPtr;

	private static nint __HandleWaterDetectedEnd_NativeFunctionPtr;

	private static nint __HandleWaterDetectedTick_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe UTextureRenderTarget2D? RT_PosA
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_PosA));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_PosA), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? RT_PosB
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_PosB));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_PosB), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? M_DrawRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_M_DrawRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_M_DrawRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MID_StampPos
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_StampPos));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_StampPos), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MID_UpdatePos
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_UpdatePos));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_UpdatePos), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MID_Ice
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_Ice));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MID_Ice), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor Clear_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clear_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clear_Color), value);
		}
	}

	public unsafe float InteractionSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionSize) = value;
		}
	}

	public unsafe float Attenuation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Attenuation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Attenuation) = value;
		}
	}

	public unsafe FVectorDouble PixelPos_Curr
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Curr));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Curr), value);
		}
	}

	public unsafe FVectorDouble PixelPos_Prev
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Prev));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Prev), value);
		}
	}

	public unsafe bool DetectingWater
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectingWater);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectingWater) = value;
		}
	}

	public unsafe UKuroTrailCollisionAsset? Config
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroTrailCollisionAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Config));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Config), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? M_Ice
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_M_Ice));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_M_Ice), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVectorDouble PixelPos_Offset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Offset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PixelPos_Offset), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vehicle/Motor/Component/BP_KuroMotorcycleFreezeWaterComponent.BP_KuroMotorcycleFreezeWaterComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroMotorcycleFreezeWaterComponent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroMotorcycleFreezeWaterComponent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearRT()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearRT_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CreateMID()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CreateMID_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void HandleWaterDetectedStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void HandleWaterDetectedStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void HandleWaterDetectedEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void HandleWaterDetectedEnd_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void HandleWaterDetectedTick(float DeltaTime, float WaterSurface, in FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__HandleWaterDetectedTick_FunctionParams* ptr = (__HandleWaterDetectedTick_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HandleWaterDetectedTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		ptr->WaterSurface = WaterSurface;
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void HandleWaterDetectedTick_Implementation(float DeltaTime, float WaterSurface, in FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__HandleWaterDetectedTick_FunctionParams* ptr = (__HandleWaterDetectedTick_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HandleWaterDetectedTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		ptr->WaterSurface = WaterSurface;
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __HandleWaterDetectedTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_KuroMotorcycleFreezeWaterComponent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
