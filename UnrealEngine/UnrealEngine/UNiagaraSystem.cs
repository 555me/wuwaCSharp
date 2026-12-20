#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraSystem")]
[UnrealStructLayout(2360, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2360)]
public class UNiagaraSystem : UFXSystemAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bDumpDebugSystemInfo;

	internal static int __PropertyOffset_bDumpDebugEmitterInfo;

	internal static int __PropertyOffset_bRequireCurrentFrameData;

	internal static int __PropertyOffset_bEvenTickWhenPaused;

	internal static byte __PropertyMask_bEvenTickWhenPaused;

	internal static int __PropertyOffset_bFixedBounds;

	internal static byte __PropertyMask_bFixedBounds;

	internal static int __PropertyOffset_bDisableExperimentalVM;

	internal static byte __PropertyMask_bDisableExperimentalVM;

	internal static int __PropertyOffset_EffectRegularType;

	internal static int __PropertyOffset_EffectType;

	internal static int __PropertyOffset_EffectType_Override;

	internal static int __PropertyOffset_bOverrideScreenSizeCullRatio;

	internal static int __PropertyOffset_ScreenSizeCullRatio;

	internal static int __PropertyOffset_bUseNDCBatch;

	internal static int __PropertyOffset_DataChannel;

	internal static int __PropertyOffset_BatchLimitNum;

	internal static int __PropertyOffset_bOverrideMaxVisibleCullDeltaTime;

	internal static int __PropertyOffset_MaxVisibleCullDeltaTime;

	internal static int __PropertyOffset_bOverrideScalabilitySettings;

	internal static int __PropertyOffset_FixedBounds;

	internal static int __PropertyOffset_bAutoDeactivate;

	internal static int __PropertyOffset_bEnableWarmup;

	internal static int __PropertyOffset_WarmupTimeScaleParameter;

	internal static int __PropertyOffset_WarmupTime;

	internal static int __PropertyOffset_WarmupTickCount;

	internal static int __PropertyOffset_WarmupTickDelta;

	internal static int __PropertyOffset_bHasSystemScriptDIsWithPerInstanceData;

	internal static int __PropertyOffset_UserDINamesReadInSystemScripts;

	private TArray<FName>? _UserDINamesReadInSystemScripts;

	public unsafe bool bDumpDebugSystemInfo
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDumpDebugSystemInfo);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDumpDebugSystemInfo) = value;
		}
	}

	public unsafe bool bDumpDebugEmitterInfo
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDumpDebugEmitterInfo);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDumpDebugEmitterInfo) = value;
		}
	}

	public unsafe bool bRequireCurrentFrameData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRequireCurrentFrameData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRequireCurrentFrameData) = value;
		}
	}

	public unsafe bool bEvenTickWhenPaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEvenTickWhenPaused) & __PropertyMask_bEvenTickWhenPaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEvenTickWhenPaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEvenTickWhenPaused) & ~__PropertyMask_bEvenTickWhenPaused) | (value ? __PropertyMask_bEvenTickWhenPaused : 0));
		}
	}

	public unsafe bool bFixedBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFixedBounds) & __PropertyMask_bFixedBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFixedBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFixedBounds) & ~__PropertyMask_bFixedBounds) | (value ? __PropertyMask_bFixedBounds : 0));
		}
	}

	public unsafe bool bDisableExperimentalVM
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableExperimentalVM) & __PropertyMask_bDisableExperimentalVM) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableExperimentalVM) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableExperimentalVM) & ~__PropertyMask_bDisableExperimentalVM) | (value ? __PropertyMask_bDisableExperimentalVM : 0));
		}
	}

	public unsafe EKuroNiagaraEffectRegularType EffectRegularType
	{
		get
		{
			return *(EKuroNiagaraEffectRegularType*)(NativePtr + __PropertyOffset_EffectRegularType);
		}
		set
		{
			*(EKuroNiagaraEffectRegularType*)(NativePtr + __PropertyOffset_EffectRegularType) = value;
		}
	}

	public unsafe UNiagaraEffectType? EffectType
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraEffectType>((void**)(NativePtr + __PropertyOffset_EffectType));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EffectType), value);
		}
	}

	public unsafe UNiagaraEffectType? EffectType_Override
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraEffectType>((void**)(NativePtr + __PropertyOffset_EffectType_Override));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EffectType_Override), value);
		}
	}

	public unsafe bool bOverrideScreenSizeCullRatio
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideScreenSizeCullRatio);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideScreenSizeCullRatio) = value;
		}
	}

	public unsafe float ScreenSizeCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio) = value;
		}
	}

	public unsafe bool bUseNDCBatch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseNDCBatch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseNDCBatch) = value;
		}
	}

	public unsafe UNiagaraDataChannelAsset? DataChannel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraDataChannelAsset>((void**)(NativePtr + __PropertyOffset_DataChannel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DataChannel), value);
		}
	}

	public unsafe int BatchLimitNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BatchLimitNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BatchLimitNum) = value;
		}
	}

	public unsafe bool bOverrideMaxVisibleCullDeltaTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideMaxVisibleCullDeltaTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideMaxVisibleCullDeltaTime) = value;
		}
	}

	public unsafe float MaxVisibleCullDeltaTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxVisibleCullDeltaTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxVisibleCullDeltaTime) = value;
		}
	}

	public unsafe bool bOverrideScalabilitySettings
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideScalabilitySettings);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideScalabilitySettings) = value;
		}
	}

	public unsafe FBox FixedBounds
	{
		get
		{
			return *(FBox*)(NativePtr + __PropertyOffset_FixedBounds);
		}
		set
		{
			*(FBox*)(NativePtr + __PropertyOffset_FixedBounds) = value;
		}
	}

	public unsafe bool bAutoDeactivate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoDeactivate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoDeactivate) = value;
		}
	}

	public unsafe bool bEnableWarmup
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableWarmup);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableWarmup) = value;
		}
	}

	public unsafe FName WarmupTimeScaleParameter
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_WarmupTimeScaleParameter);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_WarmupTimeScaleParameter) = value;
		}
	}

	public unsafe float WarmupTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WarmupTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WarmupTime) = value;
		}
	}

	public unsafe int WarmupTickCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WarmupTickCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WarmupTickCount) = value;
		}
	}

	public unsafe float WarmupTickDelta
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WarmupTickDelta);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WarmupTickDelta) = value;
		}
	}

	public unsafe bool bHasSystemScriptDIsWithPerInstanceData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasSystemScriptDIsWithPerInstanceData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasSystemScriptDIsWithPerInstanceData) = value;
		}
	}

	public TArray<FName> UserDINamesReadInSystemScripts
	{
		get
		{
			FastCheckIsValid();
			return _UserDINamesReadInSystemScripts ?? (_UserDINamesReadInSystemScripts = new TArray<FName>(NativePtr + __PropertyOffset_UserDINamesReadInSystemScripts, this));
		}
		set
		{
			UserDINamesReadInSystemScripts.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UNiagaraSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraSystem");
	}

	protected UNiagaraSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
