#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelSkeletalMesh")]
[UnrealStructLayout(1688, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1688)]
public class UEffectModelSkeletalMesh : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelSkeletalMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletalMeshRef;

	internal static int __PropertyOffset_AnimationRef;

	internal static int __PropertyOffset_AnimBlueprintClass;

	internal static int __PropertyOffset_LodBias;

	internal static int __PropertyOffset_bForceLod0;

	internal static int __PropertyOffset_ReplaceMaterials;

	private TArray<UMaterialInterface>? _ReplaceMaterials;

	internal static int __PropertyOffset_Looping;

	internal static int __PropertyOffset_Playing;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_EnableCollision;

	internal static int __PropertyOffset_HideFrames;

	internal static int __PropertyOffset_CastShadow;

	internal static int __PropertyOffset_ForbidCastToonShadow;

	internal static int __PropertyOffset_bForceRenderInBurst;

	internal static int __PropertyOffset_FloatParameters;

	private TMap<FName, FKuroCurveFloat>? _FloatParameters;

	internal static int __PropertyOffset_ColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParameters;

	internal static int __PropertyOffset_bStopAnimWhenHidden;

	internal static int __PropertyOffset_bDisableURO;

	internal static int __PropertyOffset_bSyncOwnerMaterialController;

	internal static int __PropertyOffset_bEnableKuroForceShears;

	public unsafe USkeletalMesh? SkeletalMeshRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_SkeletalMeshRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletalMeshRef), value);
		}
	}

	public unsafe UAnimationAsset? AnimationRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimationAsset>((void**)(NativePtr + __PropertyOffset_AnimationRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimationRef), value);
		}
	}

	public unsafe TSubclassOf<UAnimInstance> AnimBlueprintClass
	{
		get
		{
			return *(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_AnimBlueprintClass);
		}
		set
		{
			*(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_AnimBlueprintClass) = value;
		}
	}

	public unsafe int LodBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LodBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LodBias) = value;
		}
	}

	public unsafe bool bForceLod0
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceLod0);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceLod0) = value;
		}
	}

	public TArray<UMaterialInterface> ReplaceMaterials
	{
		get
		{
			FastCheckIsValid();
			return _ReplaceMaterials ?? (_ReplaceMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_ReplaceMaterials, this));
		}
		set
		{
			ReplaceMaterials.CopyAssign(value);
		}
	}

	public unsafe bool Looping
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Looping);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Looping) = value;
		}
	}

	public unsafe bool Playing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Playing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Playing) = value;
		}
	}

	public FKuroCurveVector Location
	{
		get
		{
			FastCheckIsValid();
			return _Location ?? (_Location = new FKuroCurveVector(NativePtr + __PropertyOffset_Location, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Location, value.NativePtr);
		}
	}

	public FKuroCurveVector Rotation
	{
		get
		{
			FastCheckIsValid();
			return _Rotation ?? (_Rotation = new FKuroCurveVector(NativePtr + __PropertyOffset_Rotation, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Rotation, value.NativePtr);
		}
	}

	public FKuroCurveVector Scale
	{
		get
		{
			FastCheckIsValid();
			return _Scale ?? (_Scale = new FKuroCurveVector(NativePtr + __PropertyOffset_Scale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Scale, value.NativePtr);
		}
	}

	public unsafe bool EnableCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableCollision) = value;
		}
	}

	public unsafe float HideFrames
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HideFrames);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HideFrames) = value;
		}
	}

	public unsafe bool CastShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CastShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CastShadow) = value;
		}
	}

	public unsafe bool ForbidCastToonShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForbidCastToonShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForbidCastToonShadow) = value;
		}
	}

	public unsafe bool bForceRenderInBurst
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceRenderInBurst);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceRenderInBurst) = value;
		}
	}

	public TMap<FName, FKuroCurveFloat> FloatParameters
	{
		get
		{
			FastCheckIsValid();
			return _FloatParameters ?? (_FloatParameters = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_FloatParameters, this));
		}
		set
		{
			FloatParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> ColorParameters
	{
		get
		{
			FastCheckIsValid();
			return _ColorParameters ?? (_ColorParameters = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_ColorParameters, this));
		}
		set
		{
			ColorParameters.CopyAssign(value);
		}
	}

	public unsafe bool bStopAnimWhenHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStopAnimWhenHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStopAnimWhenHidden) = value;
		}
	}

	public unsafe bool bDisableURO
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisableURO);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisableURO) = value;
		}
	}

	public unsafe bool bSyncOwnerMaterialController
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSyncOwnerMaterialController);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSyncOwnerMaterialController) = value;
		}
	}

	public unsafe bool bEnableKuroForceShears
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableKuroForceShears);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableKuroForceShears) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelSkeletalMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelSkeletalMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelSkeletalMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelSkeletalMesh");
	}

	protected UEffectModelSkeletalMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
