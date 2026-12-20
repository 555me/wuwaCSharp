using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelBase")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UEffectModelBase : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_LoopTime;

	internal static int __PropertyOffset_EndTime;

	internal static int __PropertyOffset_AutoPlay;

	internal static int __PropertyOffset_AutoDestroy;

	internal static int __PropertyOffset_ContinuousLoop;

	internal static int __PropertyOffset_IgnoreTimeDilation;

	internal static int __PropertyOffset_IgnoreGlobalTimeDilation;

	internal static int __PropertyOffset_UiScenePrimitive;

	internal static int __PropertyOffset_ImportanceLevel;

	internal static int __PropertyOffset_DefaultManualTime;

	internal static int __PropertyOffset_DefaultManualSpeed;

	internal static int __PropertyOffset_IgnoreDisable;

	internal static int __PropertyOffset_DisableOnMobile;

	internal static int __PropertyOffset_HideOnBurstSkill;

	internal static int __PropertyOffset_HideInOtherUltraSkill;

	internal static int __PropertyOffset_NeedDisableWithActor;

	internal static int __PropertyOffset_NeverDisableWithActor;

	internal static int __PropertyOffset_bIgnoreMeshHiddenOnRebind;

	internal static int __PropertyOffset_SuperFarProgramFlag;

	internal static int __PropertyOffset_HideForProtoPlayer;

	internal static int __PropertyOffset_OnlyShowForProtoPlayer;

	internal static int __PropertyOffset_bDebugHidden;

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe float LoopTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	public unsafe float EndTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndTime) = value;
		}
	}

	public unsafe bool AutoPlay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AutoPlay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AutoPlay) = value;
		}
	}

	public unsafe bool AutoDestroy
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AutoDestroy);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AutoDestroy) = value;
		}
	}

	public unsafe bool ContinuousLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ContinuousLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ContinuousLoop) = value;
		}
	}

	public unsafe bool IgnoreTimeDilation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreTimeDilation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreTimeDilation) = value;
		}
	}

	public unsafe bool IgnoreGlobalTimeDilation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreGlobalTimeDilation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreGlobalTimeDilation) = value;
		}
	}

	public unsafe bool UiScenePrimitive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UiScenePrimitive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UiScenePrimitive) = value;
		}
	}

	public unsafe int ImportanceLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ImportanceLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ImportanceLevel) = value;
		}
	}

	public unsafe float DefaultManualTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultManualTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultManualTime) = value;
		}
	}

	public unsafe float DefaultManualSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultManualSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultManualSpeed) = value;
		}
	}

	public unsafe bool IgnoreDisable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreDisable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreDisable) = value;
		}
	}

	public unsafe bool DisableOnMobile
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableOnMobile);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableOnMobile) = value;
		}
	}

	public unsafe bool HideOnBurstSkill
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HideOnBurstSkill);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HideOnBurstSkill) = value;
		}
	}

	public unsafe bool HideInOtherUltraSkill
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HideInOtherUltraSkill);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HideInOtherUltraSkill) = value;
		}
	}

	public unsafe bool NeedDisableWithActor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedDisableWithActor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedDisableWithActor) = value;
		}
	}

	public unsafe bool NeverDisableWithActor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeverDisableWithActor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeverDisableWithActor) = value;
		}
	}

	public unsafe bool bIgnoreMeshHiddenOnRebind
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreMeshHiddenOnRebind);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreMeshHiddenOnRebind) = value;
		}
	}

	public unsafe bool SuperFarProgramFlag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SuperFarProgramFlag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SuperFarProgramFlag) = value;
		}
	}

	public unsafe bool HideForProtoPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HideForProtoPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HideForProtoPlayer) = value;
		}
	}

	public unsafe bool OnlyShowForProtoPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_OnlyShowForProtoPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_OnlyShowForProtoPlayer) = value;
		}
	}

	public unsafe bool bDebugHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugHidden) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelBase");
	}

	protected UEffectModelBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
