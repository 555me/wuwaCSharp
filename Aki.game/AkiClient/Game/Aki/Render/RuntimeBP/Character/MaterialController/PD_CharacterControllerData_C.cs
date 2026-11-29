using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerData.PD_CharacterControllerData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_CharacterControllerData_C : UKuroMaterialControllerDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerData.PD_CharacterControllerData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DataType;

	internal static int __PropertyOffset_SpecifiedBodyType;

	internal static int __PropertyOffset_SpecifiedParts;

	private TArray<TEnumAsByte<ECharacterMeshPart>>? _SpecifiedParts;

	internal static int __PropertyOffset_SpecifiedSlotType;

	internal static int __PropertyOffset_MaterialModifyType;

	internal static int __PropertyOffset_ReplaceMaterial;

	internal static int __PropertyOffset_ReplaceMaterialMobile;

	internal static int __PropertyOffset_RevertMaterial;

	internal static int __PropertyOffset_UseRim;

	internal static int __PropertyOffset_UseOutline;

	internal static int __PropertyOffset_OutlineRevertProperty;

	internal static int __PropertyOffset_UseDissolve;

	internal static int __PropertyOffset_LoopTime;

	internal static int __PropertyOffset_RimRevertProperty;

	internal static int __PropertyOffset_RimUseTex;

	internal static int __PropertyOffset_RimChannel;

	internal static int __PropertyOffset_RimRange;

	private SMaterialControllerFloatGroup? _RimRange;

	internal static int __PropertyOffset_RimColor;

	private SMaterialControllerColorGroup? _RimColor;

	internal static int __PropertyOffset_OutlineUseTex;

	internal static int __PropertyOffset_OutlineWidth;

	private SMaterialControllerFloatGroup? _OutlineWidth;

	internal static int __PropertyOffset_OutlineColor;

	private SMaterialControllerColorGroup? _OutlineColor;

	internal static int __PropertyOffset_DissolveRevertProperty;

	internal static int __PropertyOffset_DissolveChannel;

	internal static int __PropertyOffset_DissolveProgress;

	private SMaterialControllerFloatGroup? _DissolveProgress;

	internal static int __PropertyOffset_DissolveColor;

	private SMaterialControllerColorGroup? _DissolveColor;

	internal static int __PropertyOffset_DissolveColorIntensity;

	private SMaterialControllerFloatGroup? _DissolveColorIntensity;

	internal static int __PropertyOffset_UseTextureSample;

	internal static int __PropertyOffset_TextureSampleRevertProperty;

	internal static int __PropertyOffset_UseAlphaToMask;

	internal static int __PropertyOffset_MaskTexture;

	internal static int __PropertyOffset_Rotation;

	private SMaterialControllerFloatGroup? _Rotation;

	internal static int __PropertyOffset_UVSelection;

	internal static int __PropertyOffset_TextureScaleAndOffset;

	private SMaterialControllerColorGroup? _TextureScaleAndOffset;

	internal static int __PropertyOffset_TextureSpeed;

	private SMaterialControllerColorGroup? _TextureSpeed;

	internal static int __PropertyOffset_TextureColorTint;

	private SMaterialControllerColorGroup? _TextureColorTint;

	internal static int __PropertyOffset_OutlineIntensity;

	private SMaterialControllerFloatGroup? _OutlineIntensity;

	internal static int __PropertyOffset_UseOuterOutlineEffect;

	internal static int __PropertyOffset_UseParameterModify;

	internal static int __PropertyOffset_FloatParameters;

	private TArray<SMaterialControllerFloatParameter>? _FloatParameters;

	internal static int __PropertyOffset_UseColor;

	internal static int __PropertyOffset_ColorRevertProperty;

	internal static int __PropertyOffset_BaseUseTex;

	internal static int __PropertyOffset_BaseColor;

	private SMaterialControllerColorGroup? _BaseColor;

	internal static int __PropertyOffset_BaseColorIntensity;

	private SMaterialControllerFloatGroup? _BaseColorIntensity;

	internal static int __PropertyOffset_EmissionUseTex;

	internal static int __PropertyOffset_EmissionColor;

	private SMaterialControllerColorGroup? _EmissionColor;

	internal static int __PropertyOffset_EmissionIntensity;

	private SMaterialControllerFloatGroup? _EmissionIntensity;

	internal static int __PropertyOffset_ColorParameters;

	private TArray<SMaterialControllerColorParameter>? _ColorParameters;

	internal static int __PropertyOffset_UseCustomMaterialEffect;

	internal static int __PropertyOffset_CustomRevertProperty;

	internal static int __PropertyOffset_CustomFloatParameters;

	private TArray<SMaterialControllerFloatParameter>? _CustomFloatParameters;

	internal static int __PropertyOffset_CustomColorParameters;

	private TArray<SMaterialControllerColorParameter>? _CustomColorParameters;

	internal static int __PropertyOffset_CustomTextureParameters;

	private TArray<SMaterialControllerTextureParameter>? _CustomTextureParameters;

	internal static int __PropertyOffset_UseMotionOffset;

	internal static int __PropertyOffset_MotionOffsetRevertProperty;

	internal static int __PropertyOffset_MotionOffsetLength;

	internal static int __PropertyOffset_MotionAffectVertexRange;

	internal static int __PropertyOffset_WeaponCases;

	private TArray<string>? _WeaponCases;

	internal static int __PropertyOffset_IgnoreTimeDilation;

	internal static int __PropertyOffset_HiddenAfterEffect;

	internal static int __PropertyOffset_DissolveSmooth;

	private SMaterialControllerFloatGroup? _DissolveSmooth;

	internal static int __PropertyOffset_MotionNoiseSpeed;

	private SMaterialControllerFloatGroup? _MotionNoiseSpeed;

	internal static int __PropertyOffset_UseDitherEffect;

	internal static int __PropertyOffset_DitherRevertProperty;

	internal static int __PropertyOffset_DitherValue;

	private SMaterialControllerFloatGroup? _DitherValue;

	internal static int __PropertyOffset_OtherCases;

	private TArray<string>? _OtherCases;

	internal static int __PropertyOffset_RimIntensity;

	private SMaterialControllerFloatGroup? _RimIntensity;

	internal static int __PropertyOffset_CustomPartNames;

	private TArray<string>? _CustomPartNames;

	internal static int __PropertyOffset_TextureMaskRange;

	private SMaterialControllerFloatGroup? _TextureMaskRange;

	internal static int __PropertyOffset_MaskOriginEffect;

	internal static int __PropertyOffset_UpdateAtLeastOneFrame;

	internal static int __PropertyOffset_CustomExcludePartNames;

	private TArray<string>? _CustomExcludePartNames;

	internal static int __PropertyOffset_ForceUpdateOnAdd;

	internal static int __PropertyOffset_MobileUseDifferentMaterial;

	internal static int __PropertyOffset_OnlyApplyOnLocalPlayer;

	internal static int __PropertyOffset_NeverApplyOnLocalPlayer;

	private static nint __InitCache_NativeFunctionPtr;

	public unsafe TEnumAsByte<ECharacterControllerType> DataType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterControllerType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DataType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DataType), value);
		}
	}

	public unsafe TEnumAsByte<ECharacterBodySpecifiedType> SpecifiedBodyType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterBodySpecifiedType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecifiedBodyType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecifiedBodyType), value);
		}
	}

	public TArray<TEnumAsByte<ECharacterMeshPart>> SpecifiedParts
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecifiedParts ?? (_SpecifiedParts = new TArray<TEnumAsByte<ECharacterMeshPart>>(((UnrealObject)this).NativePtr + __PropertyOffset_SpecifiedParts, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<ECharacterMeshPart>>(SpecifiedParts, value);
		}
	}

	public unsafe TEnumAsByte<ECharacterSlotSpecifiedType> SpecifiedSlotType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterSlotSpecifiedType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecifiedSlotType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecifiedSlotType), value);
		}
	}

	public unsafe TEnumAsByte<ECharacterControllerApplyType> MaterialModifyType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterControllerApplyType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialModifyType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialModifyType), value);
		}
	}

	public unsafe UMaterialInterface? ReplaceMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? ReplaceMaterialMobile
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceMaterialMobile));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceMaterialMobile), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool RevertMaterial_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertMaterial);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertMaterial) = value;
		}
	}

	public unsafe bool UseRim
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseRim);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseRim) = value;
		}
	}

	public unsafe bool UseOutline
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOutline);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOutline) = value;
		}
	}

	public unsafe bool OutlineRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineRevertProperty) = value;
		}
	}

	public unsafe bool UseDissolve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseDissolve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseDissolve) = value;
		}
	}

	public unsafe SMaterialControllerLoopTime LoopTime
	{
		get
		{
			return *(SMaterialControllerLoopTime*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(SMaterialControllerLoopTime*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	public unsafe bool RimRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimRevertProperty) = value;
		}
	}

	public unsafe bool RimUseTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimUseTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimUseTex) = value;
		}
	}

	public unsafe TEnumAsByte<ECharacterControllerChannelSwitch> RimChannel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterControllerChannelSwitch>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimChannel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RimChannel), value);
		}
	}

	public SMaterialControllerFloatGroup RimRange
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RimRange ?? (_RimRange = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_RimRange, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimRange, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerColorGroup RimColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RimColor ?? (_RimColor = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_RimColor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimColor, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool OutlineUseTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineUseTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineUseTex) = value;
		}
	}

	public SMaterialControllerFloatGroup OutlineWidth
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OutlineWidth ?? (_OutlineWidth = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineWidth, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OutlineWidth, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerColorGroup OutlineColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OutlineColor ?? (_OutlineColor = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineColor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OutlineColor, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool DissolveRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveRevertProperty) = value;
		}
	}

	public unsafe TEnumAsByte<ECharacterControllerChannelSwitch> DissolveChannel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterControllerChannelSwitch>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveChannel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveChannel), value);
		}
	}

	public SMaterialControllerFloatGroup DissolveProgress
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DissolveProgress ?? (_DissolveProgress = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveProgress, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveProgress, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerColorGroup DissolveColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DissolveColor ?? (_DissolveColor = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColor, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerFloatGroup DissolveColorIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DissolveColorIntensity ?? (_DissolveColorIntensity = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColorIntensity, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColorIntensity, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool UseTextureSample
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTextureSample);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTextureSample) = value;
		}
	}

	public unsafe bool TextureSampleRevertProperty
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextureSampleRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextureSampleRevertProperty) = value;
		}
	}

	public unsafe bool UseAlphaToMask
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAlphaToMask);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAlphaToMask) = value;
		}
	}

	public unsafe UTexture2D? MaskTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskTexture), (IUnrealUObject)(object)value);
		}
	}

	public SMaterialControllerFloatGroup Rotation
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Rotation ?? (_Rotation = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_Rotation, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Rotation, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ECharacterControllerUVSwitch> UVSelection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharacterControllerUVSwitch>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UVSelection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UVSelection), value);
		}
	}

	public SMaterialControllerColorGroup TextureScaleAndOffset
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TextureScaleAndOffset ?? (_TextureScaleAndOffset = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_TextureScaleAndOffset, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TextureScaleAndOffset, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerColorGroup TextureSpeed
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TextureSpeed ?? (_TextureSpeed = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_TextureSpeed, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TextureSpeed, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerColorGroup TextureColorTint
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TextureColorTint ?? (_TextureColorTint = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_TextureColorTint, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TextureColorTint, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerFloatGroup OutlineIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OutlineIntensity ?? (_OutlineIntensity = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_OutlineIntensity, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OutlineIntensity, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool UseOuterOutlineEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOuterOutlineEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOuterOutlineEffect) = value;
		}
	}

	public unsafe bool UseParameterModify
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseParameterModify);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseParameterModify) = value;
		}
	}

	public TArray<SMaterialControllerFloatParameter> FloatParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FloatParameters ?? (_FloatParameters = new TArray<SMaterialControllerFloatParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameters, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMaterialControllerFloatParameter>(FloatParameters, value);
		}
	}

	public unsafe bool UseColor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseColor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseColor) = value;
		}
	}

	public unsafe bool ColorRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorRevertProperty) = value;
		}
	}

	public unsafe bool BaseUseTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseUseTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseUseTex) = value;
		}
	}

	public SMaterialControllerColorGroup BaseColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BaseColor ?? (_BaseColor = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_BaseColor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BaseColor, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerFloatGroup BaseColorIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BaseColorIntensity ?? (_BaseColorIntensity = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_BaseColorIntensity, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BaseColorIntensity, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EmissionUseTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionUseTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionUseTex) = value;
		}
	}

	public SMaterialControllerColorGroup EmissionColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EmissionColor ?? (_EmissionColor = new SMaterialControllerColorGroup(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerColorGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionColor, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerFloatGroup EmissionIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EmissionIntensity ?? (_EmissionIntensity = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionIntensity, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionIntensity, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SMaterialControllerColorParameter> ColorParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ColorParameters ?? (_ColorParameters = new TArray<SMaterialControllerColorParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_ColorParameters, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMaterialControllerColorParameter>(ColorParameters, value);
		}
	}

	public unsafe bool UseCustomMaterialEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCustomMaterialEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCustomMaterialEffect) = value;
		}
	}

	public unsafe bool CustomRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomRevertProperty) = value;
		}
	}

	public TArray<SMaterialControllerFloatParameter> CustomFloatParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomFloatParameters ?? (_CustomFloatParameters = new TArray<SMaterialControllerFloatParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomFloatParameters, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMaterialControllerFloatParameter>(CustomFloatParameters, value);
		}
	}

	public TArray<SMaterialControllerColorParameter> CustomColorParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomColorParameters ?? (_CustomColorParameters = new TArray<SMaterialControllerColorParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomColorParameters, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMaterialControllerColorParameter>(CustomColorParameters, value);
		}
	}

	public TArray<SMaterialControllerTextureParameter> CustomTextureParameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomTextureParameters ?? (_CustomTextureParameters = new TArray<SMaterialControllerTextureParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTextureParameters, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMaterialControllerTextureParameter>(CustomTextureParameters, value);
		}
	}

	public unsafe bool UseMotionOffset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseMotionOffset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseMotionOffset) = value;
		}
	}

	public unsafe bool MotionOffsetRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionOffsetRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionOffsetRevertProperty) = value;
		}
	}

	public unsafe float MotionOffsetLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionOffsetLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionOffsetLength) = value;
		}
	}

	public unsafe float MotionAffectVertexRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionAffectVertexRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionAffectVertexRange) = value;
		}
	}

	public TArray<string> WeaponCases
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WeaponCases ?? (_WeaponCases = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponCases, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(WeaponCases, value);
		}
	}

	public unsafe bool IgnoreTimeDilation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreTimeDilation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreTimeDilation) = value;
		}
	}

	public unsafe bool HiddenAfterEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HiddenAfterEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HiddenAfterEffect) = value;
		}
	}

	public SMaterialControllerFloatGroup DissolveSmooth
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DissolveSmooth ?? (_DissolveSmooth = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveSmooth, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveSmooth, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMaterialControllerFloatGroup MotionNoiseSpeed
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MotionNoiseSpeed ?? (_MotionNoiseSpeed = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_MotionNoiseSpeed, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MotionNoiseSpeed, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool UseDitherEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseDitherEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseDitherEffect) = value;
		}
	}

	public unsafe bool DitherRevertProperty_DEPRECATED
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherRevertProperty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherRevertProperty) = value;
		}
	}

	public SMaterialControllerFloatGroup DitherValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DitherValue ?? (_DitherValue = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_DitherValue, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DitherValue, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<string> OtherCases
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OtherCases ?? (_OtherCases = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCases, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(OtherCases, value);
		}
	}

	public SMaterialControllerFloatGroup RimIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RimIntensity ?? (_RimIntensity = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_RimIntensity, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimIntensity, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<string> CustomPartNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomPartNames ?? (_CustomPartNames = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomPartNames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CustomPartNames, value);
		}
	}

	public SMaterialControllerFloatGroup TextureMaskRange
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TextureMaskRange ?? (_TextureMaskRange = new SMaterialControllerFloatGroup(((UnrealObject)this).NativePtr + __PropertyOffset_TextureMaskRange, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMaterialControllerFloatGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TextureMaskRange, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool MaskOriginEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskOriginEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskOriginEffect) = value;
		}
	}

	public unsafe bool UpdateAtLeastOneFrame
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateAtLeastOneFrame);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateAtLeastOneFrame) = value;
		}
	}

	public TArray<string> CustomExcludePartNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomExcludePartNames ?? (_CustomExcludePartNames = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomExcludePartNames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CustomExcludePartNames, value);
		}
	}

	public unsafe bool ForceUpdateOnAdd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceUpdateOnAdd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceUpdateOnAdd) = value;
		}
	}

	public unsafe bool MobileUseDifferentMaterial
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileUseDifferentMaterial);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileUseDifferentMaterial) = value;
		}
	}

	public unsafe bool OnlyApplyOnLocalPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyApplyOnLocalPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyApplyOnLocalPlayer) = value;
		}
	}

	public unsafe bool NeverApplyOnLocalPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeverApplyOnLocalPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeverApplyOnLocalPlayer) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerData.PD_CharacterControllerData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_CharacterControllerData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_CharacterControllerData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InitCache()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitCache_NativeFunctionPtr, (void*)null);
	}

	protected PD_CharacterControllerData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
