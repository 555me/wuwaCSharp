using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.FollowShooter;

[UnrealObjectPath("/Game/Aki/Data/Fight/FollowShooter/BP_FollowShooterConfig.BP_FollowShooterConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FollowShooterConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/FollowShooter/BP_FollowShooterConfig.BP_FollowShooterConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AutoEnable;

	internal static int __PropertyOffset_NeedUploadData;

	internal static int __PropertyOffset_NeedInputActions;

	private TArray<SInputAction>? _NeedInputActions;

	internal static int __PropertyOffset_AddTagsWhenEnable;

	private TArray<FGameplayTag>? _AddTagsWhenEnable;

	internal static int __PropertyOffset_AddTagsToPlayerWhenPossess;

	private TArray<FGameplayTag>? _AddTagsToPlayerWhenPossess;

	internal static int __PropertyOffset_DisableWhenCurrentRoleHasTags;

	private TArray<FGameplayTag>? _DisableWhenCurrentRoleHasTags;

	internal static int __PropertyOffset_AddTagsWhenCurrentRoleHasAnyTags;

	private TMap<FGameplayTag, FGameplayTagContainer>? _AddTagsWhenCurrentRoleHasAnyTags;

	internal static int __PropertyOffset_DelayDisappearMillisecond;

	internal static int __PropertyOffset_LockOnConfig;

	private SLockOnFollowShooter? _LockOnConfig;

	internal static int __PropertyOffset_AimType;

	internal static int __PropertyOffset_SightResId;

	internal static int __PropertyOffset_BornTransform;

	private SBornTransform? _BornTransform;

	internal static int __PropertyOffset_AddTagByCheckCurrentRoleTag;

	private TArray<SFollowShooterTagConfig>? _AddTagByCheckCurrentRoleTag;

	internal static int __PropertyOffset_SetEntityEnableAfterMaterialController;

	internal static int __PropertyOffset_DisableInputWhenHasTags;

	private FGameplayTagContainer? _DisableInputWhenHasTags;

	internal static int __PropertyOffset_EnablePriority;

	private TArray<SFollowShooterEnablePriorityInfo>? _EnablePriority;

	public unsafe bool AutoEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnable) = value;
		}
	}

	public unsafe bool NeedUploadData
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedUploadData);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedUploadData) = value;
		}
	}

	public TArray<SInputAction> NeedInputActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NeedInputActions ?? (_NeedInputActions = new TArray<SInputAction>(((UnrealObject)this).NativePtr + __PropertyOffset_NeedInputActions, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInputAction>(NeedInputActions, value);
		}
	}

	public TArray<FGameplayTag> AddTagsWhenEnable
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTagsWhenEnable ?? (_AddTagsWhenEnable = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTagsWhenEnable, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(AddTagsWhenEnable, value);
		}
	}

	public TArray<FGameplayTag> AddTagsToPlayerWhenPossess
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTagsToPlayerWhenPossess ?? (_AddTagsToPlayerWhenPossess = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTagsToPlayerWhenPossess, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(AddTagsToPlayerWhenPossess, value);
		}
	}

	public TArray<FGameplayTag> DisableWhenCurrentRoleHasTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DisableWhenCurrentRoleHasTags ?? (_DisableWhenCurrentRoleHasTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_DisableWhenCurrentRoleHasTags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(DisableWhenCurrentRoleHasTags, value);
		}
	}

	public TMap<FGameplayTag, FGameplayTagContainer> AddTagsWhenCurrentRoleHasAnyTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTagsWhenCurrentRoleHasAnyTags ?? (_AddTagsWhenCurrentRoleHasAnyTags = new TMap<FGameplayTag, FGameplayTagContainer>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTagsWhenCurrentRoleHasAnyTags, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FGameplayTagContainer>(AddTagsWhenCurrentRoleHasAnyTags, value);
		}
	}

	public unsafe int DelayDisappearMillisecond
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayDisappearMillisecond);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayDisappearMillisecond) = value;
		}
	}

	public SLockOnFollowShooter LockOnConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LockOnConfig ?? (_LockOnConfig = new SLockOnFollowShooter(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SLockOnFollowShooter.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int AimType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimType) = value;
		}
	}

	public unsafe string SightResId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightResId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightResId), value);
		}
	}

	public SBornTransform BornTransform
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BornTransform ?? (_BornTransform = new SBornTransform(((UnrealObject)this).NativePtr + __PropertyOffset_BornTransform, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBornTransform.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BornTransform, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SFollowShooterTagConfig> AddTagByCheckCurrentRoleTag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTagByCheckCurrentRoleTag ?? (_AddTagByCheckCurrentRoleTag = new TArray<SFollowShooterTagConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTagByCheckCurrentRoleTag, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFollowShooterTagConfig>(AddTagByCheckCurrentRoleTag, value);
		}
	}

	public unsafe bool SetEntityEnableAfterMaterialController
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetEntityEnableAfterMaterialController);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetEntityEnableAfterMaterialController) = value;
		}
	}

	public FGameplayTagContainer DisableInputWhenHasTags
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _DisableInputWhenHasTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_DisableInputWhenHasTags, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_DisableInputWhenHasTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DisableInputWhenHasTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SFollowShooterEnablePriorityInfo> EnablePriority
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EnablePriority ?? (_EnablePriority = new TArray<SFollowShooterEnablePriorityInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePriority, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFollowShooterEnablePriorityInfo>(EnablePriority, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Fight/FollowShooter/BP_FollowShooterConfig.BP_FollowShooterConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FollowShooterConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FollowShooterConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FollowShooterConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
