using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraEffect.BP_CameraEffect_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CameraEffect_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __IsDefaultLightParams_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetPPVWeatherDA_FunctionParams
	{
		[FieldOffset(0)]
		public nint WeatherDA;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPPVBlendWeight_FunctionParams
	{
		[FieldOffset(0)]
		public float BlendWeight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPPVPriority_FunctionParams
	{
		[FieldOffset(0)]
		public float Priority;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetNiagaraEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;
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

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraEffect.BP_CameraEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_全局风方向;

	internal static int __PropertyOffset_角色光照方向_水平_;

	internal static int __PropertyOffset_CurrentNS;

	internal static int __PropertyOffset_集群特效密度;

	internal static int __PropertyOffset_全局风强度;

	internal static int __PropertyOffset_Niagara_System_Objects;

	private TArray<UNiagaraSystem>? _Niagara_System_Objects;

	internal static int __PropertyOffset_角色光照亮部Hue;

	internal static int __PropertyOffset_角色光照亮部Saturation;

	internal static int __PropertyOffset_角色光照亮部Value;

	internal static int __PropertyOffset_角色光照暗部Hue;

	internal static int __PropertyOffset_角色光照暗部Saturation;

	internal static int __PropertyOffset_角色光照暗部Value;

	internal static int __PropertyOffset_角色光照边缘光Hue;

	internal static int __PropertyOffset_角色光照边缘光Saturation;

	internal static int __PropertyOffset_角色光照边缘光Value;

	internal static int __PropertyOffset_Material;

	internal static int __PropertyOffset_DynamicMaterial;

	internal static int __PropertyOffset_Mode;

	internal static int __PropertyOffset_BackgroundStrength;

	internal static int __PropertyOffset_RotationAngle;

	internal static int __PropertyOffset_BlurIntensity;

	internal static int __PropertyOffset_CircleRadius;

	internal static int __PropertyOffset_FrameThickness;

	internal static int __PropertyOffset_FrameX;

	internal static int __PropertyOffset_FrameY;

	internal static int __PropertyOffset_Line1X;

	internal static int __PropertyOffset_Line1Y;

	internal static int __PropertyOffset_Line2X;

	internal static int __PropertyOffset_Line2Y;

	internal static int __PropertyOffset_LineAlpha;

	internal static int __PropertyOffset_LineThickness;

	internal static int __PropertyOffset_EmissionPower;

	internal static int __PropertyOffset_EmissionRange;

	internal static int __PropertyOffset_EmissionStrength;

	internal static int __PropertyOffset_ShadowPower;

	internal static int __PropertyOffset_ShadowRange;

	internal static int __PropertyOffset_ShadowStrength;

	internal static int __PropertyOffset_MaskWidth;

	internal static int __PropertyOffset_MaskHeight;

	internal static int __PropertyOffset_MaskColor;

	internal static int __PropertyOffset_EmissionColor;

	internal static int __PropertyOffset_ShadowColor;

	internal static int __PropertyOffset_RhombusRadius;

	internal static int __PropertyOffset_PositionHorizon;

	internal static int __PropertyOffset_PositionVertical;

	internal static int __PropertyOffset_CircleMaskSoftness;

	internal static int __PropertyOffset_CircleMaskRadius;

	internal static int __PropertyOffset_SavedDlssFixDof;

	internal static int __PropertyOffset_HasSavedDlssFixDof;

	private static nint __IsDefaultLightParams_NativeFunctionPtr;

	private static nint __SetPPVWeatherDA_NativeFunctionPtr;

	private static nint __SetPPVBlendWeight_NativeFunctionPtr;

	private static nint __SetPPVPriority_NativeFunctionPtr;

	private static nint __SetNiagaraEffect_NativeFunctionPtr;

	private static nint __贴图画框_NativeFunctionPtr;

	private static nint __菱形遮罩_NativeFunctionPtr;

	private static nint __圆形遮罩_NativeFunctionPtr;

	private static nint __纯色遮罩_NativeFunctionPtr;

	private static nint __艺术画框_NativeFunctionPtr;

	private static nint __默认_NativeFunctionPtr;

	private static nint __SetParameter_NativeFunctionPtr;

	private static nint __关闭集群特效_NativeFunctionPtr;

	private static nint ___8彩带_NativeFunctionPtr;

	private static nint ___7蒲公英_NativeFunctionPtr;

	private static nint ___6樱花_NativeFunctionPtr;

	private static nint ___5彼岸花_NativeFunctionPtr;

	private static nint ___4竹叶_NativeFunctionPtr;

	private static nint ___3银杏叶_NativeFunctionPtr;

	private static nint ___2枫叶红_NativeFunctionPtr;

	private static nint ___1枫叶橙_NativeFunctionPtr;

	private static nint __UpdateCharacterLight_NativeFunctionPtr;

	private static nint __UpdateWindFieldDirectoin_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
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

	public unsafe float 全局风方向
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局风方向);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局风方向) = value;
		}
	}

	public unsafe float 角色光照方向_水平_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照方向_水平_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照方向_水平_) = value;
		}
	}

	public unsafe UNiagaraComponent? CurrentNS
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentNS));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentNS), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 集群特效密度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_集群特效密度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_集群特效密度) = value;
		}
	}

	public unsafe float 全局风强度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局风强度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局风强度) = value;
		}
	}

	public TArray<UNiagaraSystem> Niagara_System_Objects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Niagara_System_Objects ?? (_Niagara_System_Objects = new TArray<UNiagaraSystem>(((UnrealObject)this).NativePtr + __PropertyOffset_Niagara_System_Objects, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UNiagaraSystem>(Niagara_System_Objects, value);
		}
	}

	public unsafe float 角色光照亮部Hue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Hue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Hue) = value;
		}
	}

	public unsafe float 角色光照亮部Saturation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Saturation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Saturation) = value;
		}
	}

	public unsafe float 角色光照亮部Value
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Value);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照亮部Value) = value;
		}
	}

	public unsafe float 角色光照暗部Hue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Hue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Hue) = value;
		}
	}

	public unsafe float 角色光照暗部Saturation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Saturation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Saturation) = value;
		}
	}

	public unsafe float 角色光照暗部Value
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Value);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照暗部Value) = value;
		}
	}

	public unsafe float 角色光照边缘光Hue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Hue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Hue) = value;
		}
	}

	public unsafe float 角色光照边缘光Saturation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Saturation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Saturation) = value;
		}
	}

	public unsafe float 角色光照边缘光Value
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Value);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色光照边缘光Value) = value;
		}
	}

	public unsafe UMaterialInterface? Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DynamicMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Mode
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode) = value;
		}
	}

	public unsafe float BackgroundStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackgroundStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackgroundStrength) = value;
		}
	}

	public unsafe float RotationAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationAngle) = value;
		}
	}

	public unsafe float BlurIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlurIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlurIntensity) = value;
		}
	}

	public unsafe float CircleRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleRadius) = value;
		}
	}

	public unsafe float FrameThickness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameThickness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameThickness) = value;
		}
	}

	public unsafe float FrameX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameX) = value;
		}
	}

	public unsafe float FrameY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameY) = value;
		}
	}

	public unsafe float Line1X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1X) = value;
		}
	}

	public unsafe float Line1Y
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1Y);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line1Y) = value;
		}
	}

	public unsafe float Line2X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2X) = value;
		}
	}

	public unsafe float Line2Y
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2Y);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Line2Y) = value;
		}
	}

	public unsafe float LineAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineAlpha) = value;
		}
	}

	public unsafe float LineThickness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineThickness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LineThickness) = value;
		}
	}

	public unsafe float EmissionPower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionPower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionPower) = value;
		}
	}

	public unsafe float EmissionRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionRange) = value;
		}
	}

	public unsafe float EmissionStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionStrength) = value;
		}
	}

	public unsafe float ShadowPower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowPower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowPower) = value;
		}
	}

	public unsafe float ShadowRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowRange) = value;
		}
	}

	public unsafe float ShadowStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowStrength) = value;
		}
	}

	public unsafe float MaskWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskWidth) = value;
		}
	}

	public unsafe float MaskHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskHeight) = value;
		}
	}

	public unsafe FColor MaskColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskColor), value);
		}
	}

	public unsafe FColor EmissionColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor), value);
		}
	}

	public unsafe FColor ShadowColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShadowColor), value);
		}
	}

	public unsafe float RhombusRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RhombusRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RhombusRadius) = value;
		}
	}

	public unsafe float PositionHorizon
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionHorizon);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionHorizon) = value;
		}
	}

	public unsafe float PositionVertical
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionVertical);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionVertical) = value;
		}
	}

	public unsafe float CircleMaskSoftness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleMaskSoftness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleMaskSoftness) = value;
		}
	}

	public unsafe float CircleMaskRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleMaskRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CircleMaskRadius) = value;
		}
	}

	public unsafe int SavedDlssFixDof
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SavedDlssFixDof);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SavedDlssFixDof) = value;
		}
	}

	public unsafe bool HasSavedDlssFixDof
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasSavedDlssFixDof);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasSavedDlssFixDof) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_CameraEffect.BP_CameraEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CameraEffect_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CameraEffect_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual bool IsDefaultLightParams()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsDefaultLightParams_FunctionParams* ptr = (__IsDefaultLightParams_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsDefaultLightParams_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsDefaultLightParams_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPPVWeatherDA(UKuroWeatherDataAsset? WeatherDA)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPPVWeatherDA_FunctionParams* ptr = (__SetPPVWeatherDA_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPPVWeatherDA_NativeFunctionPtr), (void*)ptr, 1);
		ptr->WeatherDA = ((WeatherDA != null) ? ((UnrealObject)WeatherDA).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPPVWeatherDA_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPPVBlendWeight(float BlendWeight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPPVBlendWeight_FunctionParams* ptr = (__SetPPVBlendWeight_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPPVBlendWeight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BlendWeight = BlendWeight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPPVBlendWeight_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPPVPriority(float Priority)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPPVPriority_FunctionParams* ptr = (__SetPPVPriority_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPPVPriority_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Priority = Priority;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPPVPriority_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetNiagaraEffect(int Index)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetNiagaraEffect_FunctionParams* ptr = (__SetNiagaraEffect_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetNiagaraEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Index = Index;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetNiagaraEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 贴图画框()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __贴图画框_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 菱形遮罩()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __菱形遮罩_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 圆形遮罩()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __圆形遮罩_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 纯色遮罩()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __纯色遮罩_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 艺术画框()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __艺术画框_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 默认()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __默认_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetParameter()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetParameter_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 关闭集群特效()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __关闭集群特效_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _8彩带()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___8彩带_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _7蒲公英()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___7蒲公英_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _6樱花()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___6樱花_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _5彼岸花()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___5彼岸花_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _4竹叶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___4竹叶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _3银杏叶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___3银杏叶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _2枫叶红()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___2枫叶红_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _1枫叶橙()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___1枫叶橙_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCharacterLight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCharacterLight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateWindFieldDirectoin()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateWindFieldDirectoin_NativeFunctionPtr, (void*)null);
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

	protected BP_CameraEffect_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
