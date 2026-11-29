using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Seq_BP.BPGobletLiquid;

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BPGobletLiquid/BP_Prop_GobletLiquid.BP_Prop_GobletLiquid_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Prop_GobletLiquid_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBatchLiquidHeight_FunctionParams
	{
		[FieldOffset(0)]
		public float LiquidHeight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BPGobletLiquid/BP_Prop_GobletLiquid.BP_Prop_GobletLiquid_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroCollectActor;

	internal static int __PropertyOffset_NS_Fx_DrinksIngredients_Fall;

	internal static int __PropertyOffset_NS_Fx_DrinkOrnament;

	internal static int __PropertyOffset_NS_Fx_DrinksBatching02;

	internal static int __PropertyOffset_NS_Fx_DrinksBatching01;

	internal static int __PropertyOffset_NS_Fx_Liquid;

	internal static int __PropertyOffset_Liquid;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_MainColorPalette;

	internal static int __PropertyOffset_WaterLineColor;

	internal static int __PropertyOffset_WaterColor_High;

	internal static int __PropertyOffset_WaterColor_Middle;

	internal static int __PropertyOffset_WaterColor_Down;

	internal static int __PropertyOffset_FresnelColorAdd;

	internal static int __PropertyOffset_FresnelRangeWater;

	internal static int __PropertyOffset_RefractIntensity;

	internal static int __PropertyOffset_WaterRoughness;

	internal static int __PropertyOffset_WaterMetallic;

	internal static int __PropertyOffset_UPColor_Add;

	internal static int __PropertyOffset_UpLighColor;

	internal static int __PropertyOffset_Water_HighProcess;

	internal static int __PropertyOffset_Water_HighProcess_Seq;

	internal static int __PropertyOffset_DrinkBatchPosHeighScale;

	internal static int __PropertyOffset_WaterMaskCenterOffset;

	internal static int __PropertyOffset_WaterMaskWidth;

	internal static int __PropertyOffset_WaterColor_MidHighProcess;

	internal static int __PropertyOffset_WaterColor_MidHighWidth;

	internal static int __PropertyOffset_WaterColor_DownMidProcess;

	internal static int __PropertyOffset_WaterColor_DownMidWidth;

	internal static int __PropertyOffset_UpLightMask_Process;

	internal static int __PropertyOffset_BubbleIntensity;

	internal static int __PropertyOffset_BubbleSpeed;

	internal static int __PropertyOffset_DrinkOrnament_Tag;

	internal static int __PropertyOffset_DrinksBatching_Tag01;

	internal static int __PropertyOffset_DrinksBatching_Tag02;

	internal static int __PropertyOffset_DrinksIngredientsFall_Tag01;

	internal static int __PropertyOffset_DrinksIngredientsFall_Tag02;

	internal static int __PropertyOffset_DrinksIngredientsFall_LocationStart;

	internal static int __PropertyOffset_Liquid_Time;

	internal static int __PropertyOffset_DrinkOrnament_Scale;

	internal static int __PropertyOffset_DrinkOrnament_Location;

	internal static int __PropertyOffset_DrinkOrnament_Rotation;

	internal static int __PropertyOffset_DrinksBatching_Scale01;

	internal static int __PropertyOffset_DrinksBatching_Scale02;

	internal static int __PropertyOffset_DrinkBatchPosScale;

	internal static int __PropertyOffset_DrinkBatchPosOnLiquid01;

	internal static int __PropertyOffset_DrinkBatchPosOnLiquid02;

	internal static int __PropertyOffset_UseLiquidSocketPosition;

	internal static int __PropertyOffset_IsUpdateMPC;

	internal static int __PropertyOffset_IsTick;

	internal static int __PropertyOffset_LiquidLocation;

	internal static int __PropertyOffset_LiquidSocketName;

	internal static int __PropertyOffset_BatchSocketName;

	private static nint __UpdateLiquidAndFallTag_NativeFunctionPtr;

	private static nint __GetBatchLiquidHeight_NativeFunctionPtr;

	private static nint __UpdateLiquidMPC_NativeFunctionPtr;

	private static nint __PlayBatchingFallNiagara_NativeFunctionPtr;

	private static nint __PlayLiquidNiagara_NativeFunctionPtr;

	private static nint __UpdateGobletLiguid_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	public unsafe UKuroCollectActorComponent? KuroCollectActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroCollectActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroCollectActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroCollectActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_DrinksIngredients_Fall
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksIngredients_Fall));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksIngredients_Fall), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_DrinkOrnament
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinkOrnament));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinkOrnament), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_DrinksBatching02
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksBatching02));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksBatching02), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_DrinksBatching01
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksBatching01));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_DrinksBatching01), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_Liquid
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_Liquid));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_Liquid), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? Liquid
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Liquid));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Liquid), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor MainColorPalette
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainColorPalette));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainColorPalette), value);
		}
	}

	public unsafe FLinearColor WaterLineColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterLineColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterLineColor), value);
		}
	}

	public unsafe FLinearColor WaterColor_High
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_High));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_High), value);
		}
	}

	public unsafe FLinearColor WaterColor_Middle
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_Middle));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_Middle), value);
		}
	}

	public unsafe FLinearColor WaterColor_Down
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_Down));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_Down), value);
		}
	}

	public unsafe FLinearColor FresnelColorAdd
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FresnelColorAdd));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FresnelColorAdd), value);
		}
	}

	public unsafe float FresnelRangeWater
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FresnelRangeWater);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FresnelRangeWater) = value;
		}
	}

	public unsafe float RefractIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefractIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefractIntensity) = value;
		}
	}

	public unsafe float WaterRoughness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterRoughness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterRoughness) = value;
		}
	}

	public unsafe float WaterMetallic
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMetallic);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMetallic) = value;
		}
	}

	public unsafe FLinearColor UPColor_Add
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UPColor_Add));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UPColor_Add), value);
		}
	}

	public unsafe FLinearColor UpLighColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpLighColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpLighColor), value);
		}
	}

	public unsafe float Water_HighProcess
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Water_HighProcess);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Water_HighProcess) = value;
		}
	}

	public unsafe float Water_HighProcess_Seq
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Water_HighProcess_Seq);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Water_HighProcess_Seq) = value;
		}
	}

	public unsafe float DrinkBatchPosHeighScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosHeighScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosHeighScale) = value;
		}
	}

	public unsafe float WaterMaskCenterOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMaskCenterOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMaskCenterOffset) = value;
		}
	}

	public unsafe float WaterMaskWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMaskWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterMaskWidth) = value;
		}
	}

	public unsafe float WaterColor_MidHighProcess
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_MidHighProcess);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_MidHighProcess) = value;
		}
	}

	public unsafe float WaterColor_MidHighWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_MidHighWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_MidHighWidth) = value;
		}
	}

	public unsafe float WaterColor_DownMidProcess
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_DownMidProcess);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_DownMidProcess) = value;
		}
	}

	public unsafe float WaterColor_DownMidWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_DownMidWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterColor_DownMidWidth) = value;
		}
	}

	public unsafe float UpLightMask_Process
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpLightMask_Process);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpLightMask_Process) = value;
		}
	}

	public unsafe float BubbleIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleIntensity) = value;
		}
	}

	public unsafe float BubbleSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleSpeed) = value;
		}
	}

	public unsafe int DrinkOrnament_Tag
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Tag);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Tag) = value;
		}
	}

	public unsafe int DrinksBatching_Tag01
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Tag01);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Tag01) = value;
		}
	}

	public unsafe int DrinksBatching_Tag02
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Tag02);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Tag02) = value;
		}
	}

	public unsafe int DrinksIngredientsFall_Tag01
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_Tag01);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_Tag01) = value;
		}
	}

	public unsafe int DrinksIngredientsFall_Tag02
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_Tag02);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_Tag02) = value;
		}
	}

	public unsafe FVector DrinksIngredientsFall_LocationStart
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_LocationStart));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksIngredientsFall_LocationStart), value);
		}
	}

	public unsafe float Liquid_Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Liquid_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Liquid_Time) = value;
		}
	}

	public unsafe float DrinkOrnament_Scale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Scale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Scale) = value;
		}
	}

	public unsafe FVector DrinkOrnament_Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Location), value);
		}
	}

	public unsafe FRotator DrinkOrnament_Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkOrnament_Rotation), value);
		}
	}

	public unsafe float DrinksBatching_Scale01
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Scale01);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Scale01) = value;
		}
	}

	public unsafe float DrinksBatching_Scale02
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Scale02);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinksBatching_Scale02) = value;
		}
	}

	public unsafe float DrinkBatchPosScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosScale) = value;
		}
	}

	public unsafe FVector DrinkBatchPosOnLiquid01
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosOnLiquid01));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosOnLiquid01), value);
		}
	}

	public unsafe FVector DrinkBatchPosOnLiquid02
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosOnLiquid02));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrinkBatchPosOnLiquid02), value);
		}
	}

	public unsafe bool UseLiquidSocketPosition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLiquidSocketPosition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLiquidSocketPosition) = value;
		}
	}

	public unsafe bool IsUpdateMPC
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUpdateMPC);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUpdateMPC) = value;
		}
	}

	public unsafe bool IsTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick) = value;
		}
	}

	public unsafe FVectorDouble LiquidLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LiquidLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LiquidLocation), value);
		}
	}

	public unsafe FName LiquidSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LiquidSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LiquidSocketName), value);
		}
	}

	public unsafe FName BatchSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSocketName), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BPGobletLiquid/BP_Prop_GobletLiquid.BP_Prop_GobletLiquid_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Prop_GobletLiquid_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Prop_GobletLiquid_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLiquidAndFallTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLiquidAndFallTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetBatchLiquidHeight(ref float LiquidHeight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetBatchLiquidHeight_FunctionParams* ptr = (__GetBatchLiquidHeight_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBatchLiquidHeight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->LiquidHeight = LiquidHeight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetBatchLiquidHeight_NativeFunctionPtr, (void*)ptr);
		LiquidHeight = ptr->LiquidHeight;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLiquidMPC()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLiquidMPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayBatchingFallNiagara()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayBatchingFallNiagara_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayLiquidNiagara()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayLiquidNiagara_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateGobletLiguid()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateGobletLiguid_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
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
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_Prop_GobletLiquid_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
