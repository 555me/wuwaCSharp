using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Common;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStateEffect.AnimNotifyStateEffect_C")]
public class AnimNotifyStateEffect : UKuroEffectMakerANS, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly FName NameNone = new FName("None");

	[StaticVariableRuleIgnore]
	private static readonly FName TagFlagNoNiagara = new FName("NoNiagara");

	private Dictionary<USkeletalMeshComponent, AnimNotifyStateEffectParams> ParamsMap = new Dictionary<USkeletalMeshComponent, AnimNotifyStateEffectParams>();

	private bool IsInited;

	private USkeletalMeshComponent? LastMeshComp;

	private bool IsUiModelTagChecked;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStateEffect.AnimNotifyStateEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_NeedAnyTag;

	private static int __PropertyOffset_PlayNeedTags;

	private TMap<FGameplayTag, bool>? _PlayNeedTags;

	private static int __PropertyOffset_TagCheckWithOwner;

	private static int __PropertyOffset_EffectDataAssetRef;

	private TSoftObjectPtr<UEffectModelBase>? _EffectDataAssetRef;

	private static int __PropertyOffset_MobileEffectDataAssetRef;

	private TSoftObjectPtr<UEffectModelBase>? _MobileEffectDataAssetRef;

	private static int __PropertyOffset_MobileEffectDataAssetOverrides;

	private TMap<TSoftObjectPtr<UEffectModelBase>, TSoftObjectPtr<UEffectModelBase>>? _MobileEffectDataAssetOverrides;

	private static int __PropertyOffset_EffectSlotName;

	private static int __PropertyOffset_AutoDetachTime;

	private static int __PropertyOffset_IsSyncEffectTimeScale;

	private static int __PropertyOffset_TriggerMeshComponentName;

	private static int __PropertyOffset_MultiInstanceKey;

	private static int __PropertyOffset_UseSocketTransform;

	private static int __PropertyOffset_UseClipboardTransform;

	private static int __PropertyOffset_DetachWhenSkillEnd;

	private static int __PropertyOffset_IsWeaponEffect;

	private static int __PropertyOffset_WhenSkillEnd;

	private static int __PropertyOffset_FasterStop;

	private static int __PropertyOffset_RecycleWhenEnd;

	private static int __PropertyOffset_AlwaysLoop;

	private static int __PropertyOffset_PlayOnEnd;

	private static int __PropertyOffset_SyncEventTimeToEffectTime;

	private static int __PropertyOffset_SyncEventTimeContinuous;

	private static int __PropertyOffset_WithOutTag;

	private FGameplayTagContainer? _WithOutTag;

	private static int __PropertyOffset_IgnoreWhenInvisible;

	private static int __PropertyOffset_IgnoreWhenEntityNotInit;

	private static int __PropertyOffset_DisableOnVehicle;

	private static int __PropertyOffset_InPlotIgnoreEffectURO;

	private static int __PropertyOffset_NotRealAttach;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NeedAnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedAnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedAnyTag) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FGameplayTag, bool> PlayNeedTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PlayNeedTags ?? (_PlayNeedTags = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_PlayNeedTags, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool TagCheckWithOwner
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagCheckWithOwner);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagCheckWithOwner) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> EffectDataAssetRef
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectDataAssetRef ?? (_EffectDataAssetRef = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectDataAssetRef, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_EffectDataAssetRef, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> MobileEffectDataAssetRef
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MobileEffectDataAssetRef ?? (_MobileEffectDataAssetRef = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_MobileEffectDataAssetRef, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_MobileEffectDataAssetRef, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<TSoftObjectPtr<UEffectModelBase>, TSoftObjectPtr<UEffectModelBase>> MobileEffectDataAssetOverrides
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MobileEffectDataAssetOverrides ?? (_MobileEffectDataAssetOverrides = new TMap<TSoftObjectPtr<UEffectModelBase>, TSoftObjectPtr<UEffectModelBase>>(((UnrealObject)this).NativePtr + __PropertyOffset_MobileEffectDataAssetOverrides, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName EffectSlotName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSlotName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSlotName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AutoDetachTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoDetachTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoDetachTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsSyncEffectTimeScale
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSyncEffectTimeScale);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSyncEffectTimeScale) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string? TriggerMeshComponentName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerMeshComponentName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerMeshComponentName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName MultiInstanceKey
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MultiInstanceKey));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MultiInstanceKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseSocketTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSocketTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSocketTransform) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseClipboardTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseClipboardTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseClipboardTransform) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DetachWhenSkillEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachWhenSkillEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachWhenSkillEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsWeaponEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWeaponEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWeaponEffect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ESkillEffectType WhenSkillEnd
	{
		get
		{
			return *(ESkillEffectType*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhenSkillEnd);
		}
		set
		{
			*(ESkillEffectType*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhenSkillEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FasterStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FasterStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FasterStop) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RecycleWhenEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecycleWhenEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecycleWhenEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool AlwaysLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AlwaysLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AlwaysLoop) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool PlayOnEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayOnEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayOnEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SyncEventTimeToEffectTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncEventTimeToEffectTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncEventTimeToEffectTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SyncEventTimeContinuous
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncEventTimeContinuous);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncEventTimeContinuous) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer WithOutTag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _WithOutTag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_WithOutTag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_WithOutTag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WithOutTag, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IgnoreWhenInvisible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreWhenInvisible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreWhenInvisible) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IgnoreWhenEntityNotInit
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreWhenEntityNotInit);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreWhenEntityNotInit) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableOnVehicle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableOnVehicle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableOnVehicle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool InPlotIgnoreEffectURO
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InPlotIgnoreEffectURO);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InPlotIgnoreEffectURO) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NotRealAttach
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NotRealAttach);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NotRealAttach) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_ValidateAssets()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_ValidateAssets"), StaticClass(), ref num, ref num2))
		{
			return K2_ValidateAssets_Implementation();
		}
		__K2_ValidateAssets_FunctionParams* ptr = (__K2_ValidateAssets_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_ValidateAssets_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_ValidateAssets_Implementation()
	{
		return true;
	}

	private void InitDelayedEndTracking(AnimNotifyStateEffectParams param, UAnimSequenceBase? animation)
	{
		if (((UKuroEffectMakerANS)this).EndInnerAnimNotifyStatesOnStop && ((UKuroEffectMakerANS)this).DelayedEndStartFrame > 0 && animation != null)
		{
			UAnimSequence val = (UAnimSequence)(object)((animation is UAnimSequence) ? animation : null);
			float num = ((val != null && ((UAnimSequenceBase)val).SequenceLength > 0f) ? ((float)Math.Max(val.NumFrames - 1, 1) / ((UAnimSequenceBase)val).SequenceLength) : 30f);
			param.DelayedEndStartTime = (float)((UKuroEffectMakerANS)this).DelayedEndStartFrame / num;
			param.LastNotifyTime = ((UAnimNotifyState)this).GetCurrentTimeLength();
		}
	}

	private void CheckRealAttach()
	{
		NotRealAttach = ((UKuroEffectMakerANS)this).AttachLocationOnly || ((UKuroEffectMakerANS)this).AttachLocationTime > 0f || ((UKuroEffectMakerANS)this).AttachRotationTime > 0f;
	}

	private void Init()
	{
		if (!IsInited)
		{
			ParamsMap = new Dictionary<USkeletalMeshComponent, AnimNotifyStateEffectParams>();
			IsInited = true;
		}
	}

	private bool CanTriggerOnMesh(USkeletalMeshComponent meshComp)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		string text = TriggerMeshComponentName?.Trim();
		if (string.IsNullOrEmpty(text) || string.Equals(((UnrealUObject)meshComp).GetName(), text, StringComparison.Ordinal))
		{
			return true;
		}
		return (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)meshComp) == 4;
	}

	private string? GetConfiguredMobileEffectDataAssetPath()
	{
		TSoftObjectPtr<UEffectModelBase> mobileEffectDataAssetRef = MobileEffectDataAssetRef;
		string text = ((mobileEffectDataAssetRef != null) ? ((FSoftObjectPtr)mobileEffectDataAssetRef).ToAssetPathName() : null);
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			return text;
		}
		TSoftObjectPtr<UEffectModelBase> effectDataAssetRef = EffectDataAssetRef;
		TMap<TSoftObjectPtr<UEffectModelBase>, TSoftObjectPtr<UEffectModelBase>> mobileEffectDataAssetOverrides = MobileEffectDataAssetOverrides;
		TSoftObjectPtr<UEffectModelBase> val = default;
		string text2;
		if (effectDataAssetRef == null || mobileEffectDataAssetOverrides == null || !mobileEffectDataAssetOverrides.TryGetValue(effectDataAssetRef, ref val))
		{
			text2 = null;
		}
		else
		{
			text2 = ((val != null) ? ((FSoftObjectPtr)val).ToAssetPathName() : null);
		}
		if (string.IsNullOrEmpty(text2) || !(text2 != "None"))
		{
			return null;
		}
		return text2;
	}

	private string ResolveEffectDataAssetPath(USkeletalMeshComponent meshComp)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		string configuredMobileEffectDataAssetPath = GetConfiguredMobileEffectDataAssetPath();
		if (!string.IsNullOrEmpty(configuredMobileEffectDataAssetPath) && (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)meshComp) == 0)
		{
			return configuredMobileEffectDataAssetPath;
		}
		return ((FSoftObjectPtr)EffectDataAssetRef).ToAssetPathName();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Invalid comparison between Unknown and I4
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Invalid comparison between Unknown and I4
		if (meshComp == null || !CanTriggerOnMesh(meshComp))
		{
			return false;
		}
		if (IgnoreWhenInvisible && !((USceneComponent)meshComp).IsVisible())
		{
			return false;
		}
		if (IgnoreWhenEntityNotInit)
		{
			EntityHandle entityByActor = ActorUtils.GetEntityByActor(((UActorComponent)meshComp).GetOwner(), showLog: false);
			if (entityByActor != null && entityByActor.Valid)
			{
				WorldEntity? entity = entityByActor.Entity;
				if (entity != null && ((ObjectBase)entity).Valid && !((Entity)entityByActor.Entity).IsInit)
				{
					return false;
				}
			}
		}
		Init();
		CheckRealAttach();
		string effectPath = ResolveEffectDataAssetPath(meshComp);
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		bool flag = owner is TsUiSceneRoleActor;
		bool flag2 = owner is TsSkeletalObserver;
		bool isInUi = GlobalData.IsUiSceneOpen || (owner != null && owner.Tags.Contains(RenderConfig.UIName));
		if (flag | flag2)
		{
			IsUiModelTagChecked = false;
			if (!((UActorComponent)meshComp).IsComponentTickEnabled())
			{
				return true;
			}
			AActor owner2 = ((UActorComponent)meshComp).GetOwner();
			if (!UiModelTagsCheck(owner2))
			{
				IsUiModelTagChecked = true;
				return true;
			}
			SkeletalMeshEffectContext skeletalMeshEffectContext = new SkeletalMeshEffectContext();
			skeletalMeshEffectContext.SkeletalMeshComp = meshComp;
			skeletalMeshEffectContext.SourceObject = (UObject?)(object)owner2;
			skeletalMeshEffectContext.CreateFromType = EEffectCreateFromType.An;
			skeletalMeshEffectContext.AnsSlotName = EffectSlotName;
			skeletalMeshEffectContext.EndInnerAnimNotifyStatesOnStop = ((UKuroEffectMakerANS)this).EndInnerAnimNotifyStatesOnStop;
			skeletalMeshEffectContext.EndInnerAnimNotifyStatesOnStopInUi = ((UKuroEffectMakerANS)this).EndInnerAnimNotifyStatesOnStopInUi;
			FVectorDouble location = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Location);
			FName socketName = ((UKuroEffectMakerANS)this).SocketName;
			bool attached = ((UKuroEffectMakerANS)this).Attached;
			bool attachLocationOnly = ((UKuroEffectMakerANS)this).AttachLocationOnly;
			FRotator rotation = ((UKuroEffectMakerANS)this).Rotation;
			FVector scale = ((UKuroEffectMakerANS)this).Scale;
			UiEffectAnsContext uiEffectAnsContext = new UiEffectAnsContext(effectPath, meshComp, socketName, attached, attachLocationOnly, location, rotation, new FVectorDouble(ref scale), PlayOnEnd, FasterStop, skeletalMeshEffectContext, MultiInstanceKey, (USkeletalMeshComponent mesh, int handle) =>
			{
				if (EffectSystem.Instance.IsValid(handle) && ParamsMap.ContainsKey(mesh))
				{
					if (SyncEventTimeToEffectTime)
					{
						EffectSystem.Instance.FreezeHandle(handle, freeze: true, force: true);
					}
					ParamsMap[mesh].EffectHandle = handle;
				}
			});
			UiModelAnsControllerComponent uiModelAnsControllerComponent = null;
			uiModelAnsControllerComponent = ((!flag) ? ((TsSkeletalObserver)(object)owner2).Model.CheckGetComponent<UiModelAnsControllerComponent>() : ((TsUiSceneRoleActor)(object)owner2).Model.CheckGetComponent<UiModelAnsControllerComponent>());
			uiModelAnsControllerComponent.AddAns(uiEffectAnsContext);
			AnimNotifyStateEffectParams animNotifyStateEffectParams = new AnimNotifyStateEffectParams(null, uiEffectAnsContext, hasSeekTo: false, continuousSeek: false, isInUi, totalDuration);
			InitDelayedEndTracking(animNotifyStateEffectParams, animation);
			ParamsMap[meshComp] = animNotifyStateEffectParams;
			return true;
		}
		if (PlayOnEnd)
		{
			if (!string.IsNullOrEmpty(GetConfiguredMobileEffectDataAssetPath()))
			{
				if (ParamsMap.ContainsKey(meshComp))
				{
					return false;
				}
				ParamsMap[meshComp] = new AnimNotifyStateEffectParams(null, null, hasSeekTo: false, continuousSeek: false, isInUi)
				{
					EffectPath = effectPath
				};
			}
			return true;
		}
		if (ParamsMap.ContainsKey(meshComp))
		{
			return false;
		}
		if (DisableOnVehicle && owner is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterDriveVehicleComponent>() : null);
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("meshComp", meshComp);
				buffer[1] = ("outer", owner);
				buffer[2] = ("animation", animation);
				instance.Info((ELogModule)79, (ELogAuthor)51, "AnimNotifyEffect: 特效不在骑乘摩托情况下播放", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		int num = SpawnEffectInternal(meshComp, animation, notCyclic: false, effectPath);
		if (num == 0)
		{
			return false;
		}
		bool continuousSeek = SyncEventTimeContinuous;
		if (SyncEventTimeToEffectTime)
		{
			EffectSystem.Instance.FreezeHandle(num, freeze: true, force: true);
			if (((USkinnedMeshComponent)meshComp).bEnableUpdateRateOptimizations && (int)((USkinnedMeshComponent)meshComp).VisibilityBasedAnimTickOption > 1)
			{
				continuousSeek = true;
			}
		}
		AnimNotifyStateEffectParams animNotifyStateEffectParams2 = new AnimNotifyStateEffectParams(num, null, hasSeekTo: false, continuousSeek, isInUi, totalDuration)
		{
			EffectPath = effectPath
		};
		InitDelayedEndTracking(animNotifyStateEffectParams2, animation);
		ParamsMap[meshComp] = animNotifyStateEffectParams2;
		return true;
	}

	private int SpawnEffectInternal(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, bool notCyclic = false, string? effectPath = null)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner != null && !GameplayTagsCheck(owner))
		{
			return 0;
		}
		AActor owner2 = ((UActorComponent)meshComp).GetOwner();
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		AEffectSystemActor val = (AEffectSystemActor)(object)((owner is AEffectSystemActor) ? owner : null);
		SkeletalMeshEffectContext skeletalMeshEffectContext = null;
		object obj;
		if (tsBaseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		if (obj != null)
		{
			skeletalMeshEffectContext = new SkeletalMeshEffectContext(((ObjectBase)((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity).Id);
		}
		else
		{
			object obj2;
			if (tsBaseVehicle == null)
			{
				obj2 = null;
			}
			else
			{
				VehicleActorComponent? vehicleActorComponent = tsBaseVehicle.VehicleActorComponent;
				obj2 = ((vehicleActorComponent != null) ? ((EntityComponent)vehicleActorComponent).Entity : null);
			}
			if (obj2 != null)
			{
				skeletalMeshEffectContext = new SkeletalMeshEffectContext(((ObjectBase)((EntityComponent)tsBaseVehicle.VehicleActorComponent).Entity).Id);
			}
			else if (val != null)
			{
				skeletalMeshEffectContext = new SkeletalMeshEffectContext(val.GetOwnerEntityId());
				skeletalMeshEffectContext.IsSyncEffectTimeScale = IsSyncEffectTimeScale || CharacterModel.Instance.EnabledSelfCentered;
			}
			else
			{
				skeletalMeshEffectContext = new SkeletalMeshEffectContext();
			}
		}
		skeletalMeshEffectContext.SkeletalMeshComp = meshComp;
		skeletalMeshEffectContext.SourceObject = (UObject?)(object)owner2;
		skeletalMeshEffectContext.CreateFromType = EEffectCreateFromType.An;
		skeletalMeshEffectContext.AnsSlotName = EffectSlotName;
		skeletalMeshEffectContext.EndInnerAnimNotifyStatesOnStop = ((UKuroEffectMakerANS)this).EndInnerAnimNotifyStatesOnStop;
		skeletalMeshEffectContext.EndInnerAnimNotifyStatesOnStopInUi = ((UKuroEffectMakerANS)this).EndInnerAnimNotifyStatesOnStopInUi;
		skeletalMeshEffectContext.IsSyncEventTimeToEffectTime = SyncEventTimeToEffectTime;
		if (owner2 != null && owner2.ActorHasTag(TagFlagNoNiagara))
		{
			skeletalMeshEffectContext.PlayFlag |= EEffectPlayFlag.NoNiagara;
		}
		EEffectType effectType = (Info.Instance.IsGameRunning() ? EEffectType.Scene : EEffectType.Fight);
		if (Info.Instance.IsInCg())
		{
			effectType = EEffectType.Fight;
		}
		if (GlobalData.IsUiSceneOpen || owner2.Tags.Contains(RenderConfig.UIName))
		{
			effectType = EEffectType.UiScene3D;
		}
		else
		{
			object obj3;
			if (tsBaseCharacter == null)
			{
				obj3 = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
				if (characterActorComponent2 == null)
				{
					obj3 = null;
				}
				else
				{
					Entity entity = ((EntityComponent)characterActorComponent2).Entity;
					obj3 = ((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null);
				}
			}
			if (obj3 != null)
			{
				effectType = EEffectType.Fight;
			}
			else if (val != null && val.GetEffectType() == 0)
			{
				effectType = EEffectType.Fight;
			}
			else if (InPlotIgnoreEffectURO && PlotModel.Instance.IsInPlot)
			{
				effectType = EEffectType.Fight;
			}
		}
		EffectSystem.Instance.InitializeWithPreview(refresh: false);
		string text = effectPath ?? ResolveEffectDataAssetPath(meshComp);
		string text2 = null;
		if (Info.Instance.IsGameRunning())
		{
			if (tsBaseCharacter != null)
			{
				text2 = tsBaseCharacter.CharacterActorComponent?.GetReplaceEffect(text);
			}
			else if (tsBaseVehicle != null)
			{
				text2 = tsBaseVehicle.VehicleActorComponent?.GetReplaceEffect(text);
			}
		}
		else
		{
			text2 = EffectUtil.GetPreviewReplaceEffectPath(text);
		}
		string text3 = ((!string.IsNullOrEmpty(text2)) ? text2 : text);
		if (string.IsNullOrEmpty(text3))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("meshComp", meshComp);
			buffer[1] = ("outer", owner2);
			buffer[2] = ("animation", animation);
			instance.Error((ELogModule)79, (ELogAuthor)37, "[特效框架][ANS]特效路径无效", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		int num = 0;
		num = (notCyclic ? EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)owner2, new Nullable(new FTransformDouble()), text3, "[AnimNotifyStateEffect.SpawnEffectInternal]", skeletalMeshEffectContext, effectType) : EffectSystem.Instance.SpawnEffect((UObject?)(object)owner2, new Nullable(new FTransformDouble()), text3, "[AnimNotifyStateEffect.SpawnEffectInternal]", skeletalMeshEffectContext, effectType));
		EffectSystem.Instance.SetEffectNotRecord(num);
		if (num == 0 || !EffectSystem.Instance.IsValid(num))
		{
			return 0;
		}
		AttachEffectToSkill(owner2, num);
		AttachEffectToSelfCentered(owner2, num);
		AttachEffectToWeapon(meshComp, owner2, num);
		SetupTransform(EffectSystem.Instance.GetEffectActor(num), meshComp);
		EffectSystem.Instance.ForceCheckPendingInit(num);
		return num;
	}

	private void AttachEffectToSkill(AActor outer, int effectHandle)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (!(outer is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return;
		}
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null);
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj;
		if (baseSkillComponent == null)
		{
			return;
		}
		Skill.ESkillEffectType type = Skill.ESkillEffectType.None;
		if (DetachWhenSkillEnd || WhenSkillEnd != ESkillEffectType.None)
		{
			if (DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.None)
			{
				type = Skill.ESkillEffectType.Detach;
			}
			else if (!DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.None)
			{
				type = Skill.ESkillEffectType.UnDetach;
			}
			else if (DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.EndEffect)
			{
				type = Skill.ESkillEffectType.DetachEnd;
			}
			else if (DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.DestroyEffect)
			{
				type = Skill.ESkillEffectType.DetachDestroy;
			}
			else if (!DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.EndEffect)
			{
				type = Skill.ESkillEffectType.UnDetachEnd;
			}
			else if (!DetachWhenSkillEnd && WhenSkillEnd == ESkillEffectType.DestroyEffect)
			{
				type = Skill.ESkillEffectType.UnDetachDestroy;
			}
		}
		baseSkillComponent.AttachEffectToSkill(effectHandle, type, ((UKuroEffectMakerANS)this).SocketName, -1f);
	}

	private void AttachEffectToSelfCentered(AActor outer, int effectHandle)
	{
		if (!(outer is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter))
		{
			return;
		}
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null);
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj;
		if (baseSkillComponent == null || baseSkillComponent.CurrentSkill == null)
		{
			CharacterActorComponent? characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
			object obj2;
			if (characterActorComponent2 == null)
			{
				obj2 = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
				obj2 = ((entity2 != null) ? entity2.GetComponent<CharacterSelfCenterComponent>() : null);
			}
			CharacterSelfCenterComponent characterSelfCenterComponent = (CharacterSelfCenterComponent)obj2;
			if (characterSelfCenterComponent != null && ((EntityComponent)characterSelfCenterComponent).Valid)
			{
				characterSelfCenterComponent.AddEffect(effectHandle);
			}
		}
	}

	private void AttachEffectToWeapon(USkeletalMeshComponent meshComp, AActor outer, int effectHandle)
	{
		if (!IsWeaponEffect || !(outer is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return;
		}
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterWeaponComponent>() : null);
		}
		CharacterWeaponComponent characterWeaponComponent = (CharacterWeaponComponent)obj;
		if (characterWeaponComponent == null || !((EntityComponent)characterWeaponComponent).Valid)
		{
			return;
		}
		CharacterWeapon[] characterWeapons = characterWeaponComponent.GetWeaponMesh().CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			if ((object)characterWeapon.Mesh == meshComp)
			{
				characterWeapon.AddBuffEffect(effectHandle);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Invalid comparison between Unknown and I4
		if (!ParamsMap.TryGetValue(meshComp, out AnimNotifyStateEffectParams value))
		{
			return false;
		}
		if (value.DelayedEndStartTime > 0f)
		{
			value.LastNotifyTime = ((UAnimNotifyState)this).GetCurrentTimeLength();
		}
		int? handleId = value.EffectHandle;
		if (!handleId.HasValue || !EffectSystem.Instance.IsValid(handleId.Value))
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (DisableOnVehicle && owner is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterDriveVehicleComponent>() : null);
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5)
			{
				return StopEffectInternal(meshComp, animation, "[动画:" + ((UnrealUObject)animation).GetName() + "，AnimNotifyStateEffect StopEffectOnVehicle ]");
			}
		}
		if (NotRealAttach && ((UKuroEffectMakerANS)this).SocketName != NameNone)
		{
			float totalPassTime = EffectSystem.Instance.GetTotalPassTime(handleId.Value);
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(handleId.Value);
			FTransformDouble val = ((USceneComponent)meshComp).D_GetSocketTransform(((UKuroEffectMakerANS)this).SocketName, (ERelativeTransformSpace)0);
			if (((UKuroEffectMakerANS)this).AttachLocationOnly || ((UKuroEffectMakerANS)this).AttachLocationTime > totalPassTime)
			{
				FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Location);
				effectActor.D_K2_SetActorLocation(val.TransformPosition(ref val2), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
			}
			if (((UKuroEffectMakerANS)this).AttachRotationTime > totalPassTime)
			{
				FRotator rotation = ((UKuroEffectMakerANS)this).Rotation;
				FQuat val3 = rotation.Quaternion();
				FQuat val4 = val.TransformRotation(ref val3);
				rotation = val4.Rotator();
				effectActor.K2_SetActorRotation(in rotation, bTeleportPhysics: false);
			}
		}
		if (SyncEventTimeToEffectTime)
		{
			if (value.HasSeekTo)
			{
				value.HasSeekTo = false;
				EffectSystem.Instance.FreezeHandle(handleId.Value, freeze: false, force: true);
			}
			if (EffectSystem.Instance.IsHandleFreeze(handleId.Value) && EffectSystem.Instance.HandleSeekToTime(handleId.Value, ((UAnimNotifyState)this).CurrentTimeLength, autoLoop: false, force: true) && !value.ContinuousSeek)
			{
				if (((USkinnedMeshComponent)meshComp).bEnableUpdateRateOptimizations && (int)((USkinnedMeshComponent)meshComp).VisibilityBasedAnimTickOption > 1)
				{
					value.ContinuousSeek = true;
					return true;
				}
				if (value.IsInUi)
				{
					TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)1, true, (Action<float>)((float deltaTime) =>
					{
						EffectSystem.Instance.FreezeHandle(handleId.Value, freeze: false, force: true);
					}));
				}
				else
				{
					value.HasSeekTo = true;
				}
			}
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (meshComp == null || (!CanTriggerOnMesh(meshComp) && !ParamsMap.ContainsKey(meshComp)))
		{
			return false;
		}
		ParamsMap.TryGetValue(meshComp, out AnimNotifyStateEffectParams value);
		if (value != null && value.DelayedEndStartTime > 0f)
		{
			if (((UKuroEffectMakerANS)this).HasBranchingPointEndTime)
			{
				value.LastNotifyTime = ((UAnimNotifyState)this).GetCurrentTimeLength();
			}
			value.StopBeforeDelayedEnd = value.IsNotifyInterrupted(value.LastNotifyTime) && value.LastNotifyTime + 0.0001f < value.DelayedEndStartTime;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if ((owner is TsUiSceneRoleActor || owner is TsSkeletalObserver) ? true : false)
		{
			if (value == null)
			{
				if (!IsUiModelTagChecked)
				{
					Log.Instance.Error((ELogModule)79, (ELogAuthor)44, "AnimNotifyStateEffect未成对，UiEffectAnsContext为空", default(ReadOnlySpan<(string, object)>));
				}
				return false;
			}
			if (value.UiEffectAnsContext == null)
			{
				if (!IsUiModelTagChecked)
				{
					Log.Instance.Error((ELogModule)79, (ELogAuthor)44, "AnimNotifyStateEffect未成对，UiEffectAnsContext为空", default(ReadOnlySpan<(string, object)>));
				}
				return false;
			}
			UiModelBase uiModelBase = ((owner is TsUiSceneRoleActor tsUiSceneRoleActor) ? tsUiSceneRoleActor.Model : ((TsSkeletalObserver)(object)owner).Model);
			if (uiModelBase != null)
			{
				UiModelAnsControllerComponent? uiModelAnsControllerComponent = uiModelBase.CheckGetComponent<UiModelAnsControllerComponent>();
				float currentTimeLength = ((value.DelayedEndStartTime > 0f) ? value.LastNotifyTime : ((UAnimNotifyState)this).GetCurrentTimeLength());
				uiModelAnsControllerComponent.ReduceAns(value.UiEffectAnsContext, value.IsNotifyInterrupted(currentTimeLength), value.StopBeforeDelayedEnd);
				ParamsMap.Remove(meshComp);
				return true;
			}
			return false;
		}
		if (PlayOnEnd)
		{
			if (!string.IsNullOrEmpty(GetConfiguredMobileEffectDataAssetPath()) && value == null)
			{
				return false;
			}
			string effectPath = value?.EffectPath;
			ParamsMap.Remove(meshComp);
			if (IgnoreWhenInvisible && !((USceneComponent)meshComp).IsVisible())
			{
				return false;
			}
			if (IgnoreWhenEntityNotInit)
			{
				EntityHandle entityByActor = ActorUtils.GetEntityByActor(((UActorComponent)meshComp).GetOwner(), showLog: false);
				if (entityByActor != null && entityByActor.Valid)
				{
					WorldEntity? entity = entityByActor.Entity;
					if (entity != null && ((ObjectBase)entity).Valid && !((Entity)entityByActor.Entity).IsInit)
					{
						return false;
					}
				}
			}
			if (!(owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
			{
				return SpawnEffectInternal(meshComp, animation, notCyclic: true, effectPath) != 0;
			}
			Entity obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			BaseTagComponent obj2 = ((obj != null) ? obj.GetComponent<BaseTagComponent>() : null);
			if (obj2 == null || !obj2.HasAnyTag(GameplayTagUtils.ConvertFromUeContainer(WithOutTag)))
			{
				return SpawnEffectInternal(meshComp, animation, notCyclic: true, effectPath) != 0;
			}
		}
		return StopEffectInternal(meshComp, animation, "[动画:" + ((UnrealUObject)animation).GetName() + "，AnimNotifyStateEffect.K2_NotifyEnd]");
	}

	private bool StopEffectInternal(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, string reason)
	{
		if (!ParamsMap.ContainsKey(meshComp))
		{
			return false;
		}
		AnimNotifyStateEffectParams animNotifyStateEffectParams = ParamsMap[meshComp];
		ParamsMap.Remove(meshComp);
		if (animNotifyStateEffectParams.EffectHandle.HasValue)
		{
			if (animNotifyStateEffectParams.HasSeekTo)
			{
				EffectSystem.Instance.FreezeHandle(animNotifyStateEffectParams.EffectHandle.Value, freeze: false, force: true);
			}
			bool stopBeforeDelayedEnd = animNotifyStateEffectParams.StopBeforeDelayedEnd;
			if (stopBeforeDelayedEnd)
			{
				EffectSystem.Instance.SetEffectHidden(animNotifyStateEffectParams.EffectHandle.Value, bHidden: true);
			}
			EffectSystem.Instance.StopEffectById(animNotifyStateEffectParams.EffectHandle.Value, reason, FasterStop | stopBeforeDelayedEnd);
		}
		return true;
	}

	private bool GameplayTagsCheck(AActor outer)
	{
		BaseTagComponent baseTagComponent = null;
		if (outer is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			baseTagComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseTagComponent>() : null);
		}
		else if (outer is TsBaseVehicle tsBaseVehicle)
		{
			Entity? entityNoBlueprint2 = tsBaseVehicle.GetEntityNoBlueprint();
			baseTagComponent = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<BaseTagComponent>() : null);
		}
		else if (TagCheckWithOwner)
		{
			int num = 0;
			if (outer is TsEffectActor tsEffectActor)
			{
				num = tsEffectActor.OwnerEntityId;
			}
			else
			{
				AEffectSystemActor val = (AEffectSystemActor)(object)((outer is AEffectSystemActor) ? outer : null);
				if (val != null)
				{
					num = val.GetOwnerEntityId();
				}
			}
			if (num != 0)
			{
				EntityHandle? entityById = CreatureModel.Instance.GetEntityById(num);
				object obj;
				if (entityById == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityById.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
				}
				baseTagComponent = (BaseTagComponent)obj;
			}
		}
		if (baseTagComponent == null)
		{
			return true;
		}
		return TsAnimNotifyUtils.CheckTags(NeedAnyTag, PlayNeedTags, baseTagComponent.HasTag);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_PostChangeProperty(FName propertyName)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_PostChangeProperty"), StaticClass(), ref num, ref num2))
		{
			return K2_PostChangeProperty_Implementation(propertyName);
		}
		__K2_PostChangeProperty_FunctionParams* ptr = (__K2_PostChangeProperty_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&((__K2_PostChangeProperty_FunctionParams)ptr).PropertyName, propertyName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_PostChangeProperty_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_PostChangeProperty_Implementation(FName propertyName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		string stringPointer;
		if (propertyName == RenderConfig.UseSocketTransform2)
		{
			UseSocketTransform = false;
			if (LastMeshComp != null)
			{
				FTransformDouble val = ((USceneComponent)LastMeshComp).D_GetSocketTransform(((UKuroEffectMakerANS)this).SocketName, (ERelativeTransformSpace)3);
				FVector location = UKismetMathLibrary.Conv_VectorDoubleToVector(val.GetLocation());
				((UKuroEffectMakerANS)this).Location = location;
				FQuat rotation = val.GetRotation();
				((UKuroEffectMakerANS)this).Rotation = rotation.Rotator();
				FVector scale3D = val.GetScale3D();
				FVector scale = UKismetMathLibrary.Conv_VectorDoubleToVector(FVectorDouble.op_Implicit(ref scale3D));
				((UKuroEffectMakerANS)this).Scale = scale;
			}
		}
		else if (propertyName == RenderConfig.UseClipboardTransform2)
		{
			UseClipboardTransform = false;
			stringPointer = string.Empty;
			UKuroRenderingRuntimeBPPluginBPLibrary.ClipboardPaste_EditorOnly(ref stringPointer);
			string text = getSubString("Translation=(");
			FVector location2 = ((UKuroEffectMakerANS)this).Location;
			bool flag = false;
			UKismetStringLibrary.Conv_StringToVector(text, ref location2, ref flag);
			if (flag)
			{
				((UKuroEffectMakerANS)this).Location = location2;
			}
			string text2 = getSubString("Rotation=(");
			FRotator rotation2 = ((UKuroEffectMakerANS)this).Rotation;
			UKismetStringLibrary.Conv_StringToRotator(text2, ref rotation2, ref flag);
			if (flag)
			{
				((UKuroEffectMakerANS)this).Rotation = rotation2;
			}
			string text3 = getSubString("Scale3D=(");
			FVector scale2 = ((UKuroEffectMakerANS)this).Scale;
			UKismetStringLibrary.Conv_StringToVector(text3, ref scale2, ref flag);
			if (flag)
			{
				((UKuroEffectMakerANS)this).Scale = scale2;
			}
		}
		return true;
		string getSubString(string findString)
		{
			string text4 = stringPointer;
			int num = text4.IndexOf(findString);
			if (num >= 0)
			{
				int num2 = text4.IndexOf(')', num);
				if (num2 >= 0)
				{
					return text4.Substring(num + findString.Length, num2 - (num + findString.Length));
				}
			}
			return "";
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStateEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		string text = ((FSoftObjectPtr)EffectDataAssetRef).ToAssetPathName();
		if (text != null)
		{
			return UBlueprintPathsLibrary.GetBaseFilename(text, true);
		}
		return "特效数据状态";
	}

	public void SetupTransform(OneOf<KuroEffectActorHandle, AActor> owner, USkeletalMeshComponent meshComp)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		FRotator rotation;
		if (((UKuroEffectMakerANS)this).Attached && !NotRealAttach)
		{
			owner.K2_AttachToComponent((USceneComponent?)(object)meshComp, ((UKuroEffectMakerANS)this).SocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
			FVectorDouble val = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Location);
			FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Scale);
			rotation = ((UKuroEffectMakerANS)this).Rotation;
			FVector val3 = FVectorDouble.op_Implicit(ref val2);
			owner.D_K2_SetActorRelativeTransform(new FTransformDouble(ref rotation, ref val, ref val3), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
		}
		else
		{
			FTransformDouble val4 = ((USceneComponent)meshComp).D_GetSocketTransform(((UKuroEffectMakerANS)this).SocketName, (ERelativeTransformSpace)0);
			FVectorDouble val5 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Location);
			FVectorDouble location = val4.TransformPosition(ref val5);
			rotation = ((UKuroEffectMakerANS)this).Rotation;
			FQuat val6 = rotation.Quaternion();
			FQuat val7 = val4.TransformRotation(ref val6);
			rotation = val7.Rotator();
			owner.D_K2_SetActorLocationAndRotation(in location, in rotation, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
			owner.D_SetActorScale3D(UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerANS)this).Scale));
		}
	}

	private bool UiModelTagsCheck(AActor outer)
	{
		List<UiModelTagComponent> selfAndOwnerComponents = UiModelUtil.Instance.GetSelfAndOwnerComponents<UiModelTagComponent>(outer, TagCheckWithOwner);
		if (selfAndOwnerComponents.Count == 0)
		{
			return true;
		}
		foreach (UiModelTagComponent item in selfAndOwnerComponents)
		{
			if (TsAnimNotifyUtils.CheckTags(NeedAnyTag, PlayNeedTags, item.ContainsTagById))
			{
				return true;
			}
		}
		return false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStateEffect.AnimNotifyStateEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyStateEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyStateEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyStateEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_ValidateAssets_Implementation(__K2_ValidateAssets_FunctionParams* __Params)
	{
		((__K2_ValidateAssets_FunctionParams)__Params).__Result = K2_ValidateAssets_Implementation();
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_K2_PostChangeProperty_Implementation(__K2_PostChangeProperty_FunctionParams* __Params)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((__K2_PostChangeProperty_FunctionParams)__Params).__Result = K2_PostChangeProperty_Implementation(((__K2_PostChangeProperty_FunctionParams)__Params).PropertyName);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}

	static AnimNotifyStateEffect()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
