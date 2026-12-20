using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyEffect.AnimNotifyEffect_C")]
public class AnimNotifyEffect : UKuroEffectMakerAN, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const int DISTANCE_EFFECT_ON_FLOOR = 1;

	private const int DISTANCE_FOOT_TO_EFFECT = 10;

	private const int DETECT_DEPTH = 100;

	private const string PROFILE_KEY = "AnimNotifyEffect";

	protected USkeletalMeshComponent? LastSkeletalMesh;

	private static Vector? TmpVector;

	private static Vector? TmpVector2;

	private static Vector? TmpVector3;

	private static Vector? TmpVector4;

	private static Quat? TmpQuat;

	private static Vector? SocketLocation;

	private static Nullable SocketNameLeftFoot;

	private static Nullable SocketNameRightFoot;

	private static UTraceLineElement? LineTrace;

	[StaticVariableRuleIgnore]
	private static readonly Stat NotifyStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat CreateEffectContextStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat SpawnEffectStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat AttachEffectToSkillStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat SetupTransformStat;

	[StaticVariableRuleIgnore]
	private static readonly FName NameNone;

	[StaticVariableRuleIgnore]
	private static readonly FName TagFlagNoNiagara;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyEffect.AnimNotifyEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_NeedAnyTag;

	private static int __PropertyOffset_PlayNeedTags;

	private TMap<FGameplayTag, bool>? _PlayNeedTags;

	private static int __PropertyOffset_EffectDataAssetRef;

	private TSoftObjectPtr<UEffectModelBase>? _EffectDataAssetRef;

	private static int __PropertyOffset_IsSyncEffectTimeScale;

	private static int __PropertyOffset_LocationType;

	private static int __PropertyOffset_RightOrLeftFoot;

	private static int __PropertyOffset_DebugTrace;

	private static int __PropertyOffset_UseSocketTransform;

	private static int __PropertyOffset_TraceFrom;

	private static int __PropertyOffset_TraceTo;

	private static int __PropertyOffset_UseClipboardTransform;

	private static int __PropertyOffset_DetachWhenSkillEnd;

	private static int __PropertyOffset_AttachTimeLength;

	private static int __PropertyOffset_WhenSkillEnd;

	private static int __PropertyOffset_WhenSkillEndEnableTime;

	private static int __PropertyOffset_IgnoreWhenInvisible;

	private static int __PropertyOffset_DisableOnVehicle;

	private static int __PropertyOffset_LockInitialBoneTarget;

	private static int __PropertyOffset_InitialTargetBone;

	private static int __PropertyOffset_InitialBoneTransform;

	private static int __PropertyOffset_InitialTargetOffset;

	private static int __PropertyOffset_InitialTargetUseCharacterForward;

	private static int __PropertyOffset_InitialTargetParameter;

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
	public TSoftObjectPtr<UEffectModelBase> EffectDataAssetRef
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectDataAssetRef ?? (_EffectDataAssetRef = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectDataAssetRef, (UnrealObject)(object)this));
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
	public unsafe EAnimNotifyEffectLocationType LocationType
	{
		get
		{
			return *(EAnimNotifyEffectLocationType*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType);
		}
		set
		{
			*(EAnimNotifyEffectLocationType*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RightOrLeftFoot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightOrLeftFoot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightOrLeftFoot) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugTrace
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTrace);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTrace) = value;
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
	public unsafe FVector TraceFrom
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceFrom));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceFrom), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector TraceTo
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceTo));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceTo), value);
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
	public unsafe float AttachTimeLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachTimeLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachTimeLength) = value;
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
	public unsafe float WhenSkillEndEnableTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhenSkillEndEnableTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhenSkillEndEnableTime) = value;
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
	public unsafe bool LockInitialBoneTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockInitialBoneTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockInitialBoneTarget) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName InitialTargetBone
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetBone));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetBone), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FTransform InitialBoneTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialBoneTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialBoneTransform), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector InitialTargetOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool InitialTargetUseCharacterForward
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetUseCharacterForward);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetUseCharacterForward) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName InitialTargetParameter
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetParameter));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialTargetParameter), value);
		}
	}

	static AnimNotifyEffect()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		TmpVector = null;
		TmpVector2 = null;
		TmpVector3 = null;
		TmpVector4 = null;
		TmpQuat = null;
		SocketLocation = null;
		SocketNameLeftFoot = null;
		SocketNameRightFoot = null;
		LineTrace = null;
		NotifyStat = Stat.Create("K2_Notify", "", "");
		CreateEffectContextStat = Stat.Create("K2_Notify.CreateEffectContext", "", "");
		SpawnEffectStat = Stat.Create("K2_Notify.SpawnEffect", "", "");
		AttachEffectToSkillStat = Stat.Create("K2_Notify.AttachEffectToSkill", "", "");
		SetupTransformStat = Stat.Create("K2_Notify.SetupTransform", "", "");
		NameNone = new FName("None");
		TagFlagNoNiagara = new FName("NoNiagara");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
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
		if (((object)this).GetType() == typeof(AnimNotifyEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_ValidateAssets"), StaticClass(), ref num, ref num2))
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

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Invalid comparison between Unknown and I4
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		LastSkeletalMesh = meshComp;
		if (IgnoreWhenInvisible && !((USceneComponent)meshComp).IsVisible())
		{
			return false;
		}
		AActor owner = ((UActorComponent)LastSkeletalMesh).GetOwner();
		string text = ((FSoftObjectPtr)EffectDataAssetRef).ToAssetPathName();
		if (text == null || text.Length == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("meshComp", meshComp);
			buffer[1] = ("outer", owner);
			buffer[2] = ("animation", animation);
			instance.Error((ELogModule)79, (ELogAuthor)3, "特效路径无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!Info.Instance.IsInCg() && owner is TsBaseCharacter outer && !GameplayTagsCheck(outer))
		{
			return false;
		}
		if (DisableOnVehicle && owner is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterDriveVehicleComponent>() : null);
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("meshComp", meshComp);
				buffer2[1] = ("outer", owner);
				buffer2[2] = ("animation", animation);
				instance2.Info((ELogModule)79, (ELogAuthor)51, "AnimNotifyEffect: 特效不在骑乘摩托情况下播放", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
		}
		EffectSystem.Instance.InitializeWithPreview(refresh: false);
		EEffectType effectType = (Info.Instance.IsGameRunning() ? EEffectType.Scene : EEffectType.Fight);
		if (Info.Instance.IsInCg())
		{
			effectType = EEffectType.Fight;
		}
		if (GlobalData.IsUiSceneOpen || owner.Tags.Contains(RenderConfig.UIName))
		{
			effectType = EEffectType.UiScene3D;
		}
		else
		{
			if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
			{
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
				if (obj != null)
				{
					effectType = EEffectType.Fight;
					goto IL_021c;
				}
			}
			AEffectSystemActor val = (AEffectSystemActor)(object)((owner is AEffectSystemActor) ? owner : null);
			if (val != null && val.GetEffectType() == 0)
			{
				effectType = EEffectType.Fight;
			}
		}
		goto IL_021c;
		IL_021c:
		SkeletalMeshEffectContext skeletalMeshEffectContext = null;
		if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent2 } tsBaseCharacter3 && ((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null) != null)
		{
			CharacterActorComponent? characterActorComponent3 = tsBaseCharacter3.CharacterActorComponent;
			skeletalMeshEffectContext = new SkeletalMeshEffectContext((characterActorComponent3 != null) ? new int?(((ObjectBase)((EntityComponent)characterActorComponent3).Entity).Id) : ((int?)null));
		}
		else if (owner is TsBaseVehicle { VehicleActorComponent: var vehicleActorComponent } tsBaseVehicle && ((vehicleActorComponent != null) ? ((EntityComponent)vehicleActorComponent).Entity : null) != null)
		{
			VehicleActorComponent? vehicleActorComponent2 = tsBaseVehicle.VehicleActorComponent;
			skeletalMeshEffectContext = new SkeletalMeshEffectContext((vehicleActorComponent2 != null) ? new int?(((ObjectBase)((EntityComponent)vehicleActorComponent2).Entity).Id) : ((int?)null));
		}
		else
		{
			AEffectSystemActor val2 = (AEffectSystemActor)(object)((owner is AEffectSystemActor) ? owner : null);
			if (val2 != null)
			{
				skeletalMeshEffectContext = new SkeletalMeshEffectContext(val2.GetOwnerEntityId());
				skeletalMeshEffectContext.IsSyncEffectTimeScale = IsSyncEffectTimeScale || (CharacterModel.Instance?.EnabledSelfCentered ?? false);
			}
			else
			{
				skeletalMeshEffectContext = new SkeletalMeshEffectContext();
			}
		}
		skeletalMeshEffectContext.SkeletalMeshComp = meshComp;
		skeletalMeshEffectContext.SourceObject = (UObject?)(object)owner;
		skeletalMeshEffectContext.DisablePostProcess = IsDisablePostProcess(meshComp);
		skeletalMeshEffectContext.CreateFromType = EEffectCreateFromType.An;
		if (owner != null && owner.ActorHasTag(TagFlagNoNiagara))
		{
			skeletalMeshEffectContext.PlayFlag |= EEffectPlayFlag.NoNiagara;
		}
		string text2 = null;
		if (Info.Instance.IsGameRunning())
		{
			if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent4 })
			{
				text2 = characterActorComponent4?.GetReplaceEffect(text);
			}
			else if (owner is TsBaseVehicle { VehicleActorComponent: var vehicleActorComponent3 })
			{
				text2 = vehicleActorComponent3?.GetReplaceEffect(text);
			}
		}
		else
		{
			text2 = EffectUtil.GetPreviewReplaceEffectPath(text);
		}
		string text3 = ((!string.IsNullOrEmpty(text2)) ? text2 : text);
		if (string.IsNullOrEmpty(text3))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("meshComp", meshComp);
			buffer3[1] = ("outer", owner);
			buffer3[2] = ("animation", animation);
			instance3.Error((ELogModule)79, (ELogAuthor)37, "[特效框架][AN]特效路径无效", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		Action<int> beforePlayCallback = null;
		if (LockInitialBoneTarget && InitialTargetBone != NameNone && InitialTargetParameter != NameNone && ((USkinnedMeshComponent)meshComp).GetBoneIndex(InitialTargetBone) >= 0)
		{
			FTransform initialBoneTransform = InitialBoneTransform;
			FVector val3 = (InitialTargetUseCharacterForward ? FVector.ZeroVector : InitialTargetOffset);
			FVector val4 = initialBoneTransform.TransformPosition(ref val3);
			FTransformDouble val5 = ((USceneComponent)meshComp).D_K2_GetComponentToWorld();
			FVectorDouble val6 = new FVectorDouble(ref val4);
			FVectorDouble targetWorld = val5.TransformPosition(ref val6);
			if (InitialTargetUseCharacterForward)
			{
				USkeletalMeshComponent val7 = meshComp;
				AActor owner2 = ((UActorComponent)meshComp).GetOwner();
				ACharacter val8 = (ACharacter)(object)((owner2 is ACharacter) ? owner2 : null);
				bool flag = false;
				USceneComponent attachParent = ((USceneComponent)meshComp).GetAttachParent();
				for (int i = 0; i < 32; i++)
				{
					if (!((UnrealObject)attachParent).IsValid())
					{
						break;
					}
					if (!flag)
					{
						USkeletalMeshComponent val9 = (USkeletalMeshComponent)(object)((attachParent is USkeletalMeshComponent) ? attachParent : null);
						if (val9 != null)
						{
							val7 = val9;
							flag = true;
						}
					}
					AActor owner3 = ((UActorComponent)attachParent).GetOwner();
					ACharacter val10 = (ACharacter)(object)((owner3 is ACharacter) ? owner3 : null);
					if (val10 != null)
					{
						val8 = val10;
						break;
					}
					attachParent = attachParent.GetAttachParent();
				}
				FVectorDouble val11;
				if (val8 == null)
				{
					val5 = ((USceneComponent)val7).D_K2_GetComponentToWorld();
					val6 = new FVectorDouble((double)(0f - InitialTargetOffset.X), (double)InitialTargetOffset.Y, (double)InitialTargetOffset.Z);
					val11 = val5.TransformVectorNoScale(ref val6);
				}
				else
				{
					val5 = ((AActor)val8).D_GetTransform();
					FVectorDouble val12 = new FVectorDouble((double)InitialTargetOffset.Y, (double)InitialTargetOffset.X, (double)InitialTargetOffset.Z);
					val11 = val5.TransformVectorNoScale(ref val12);
				}
				FVectorDouble val13 = val11;
				targetWorld = new FVectorDouble(targetWorld.X + val13.X, targetWorld.Y + val13.Y, targetWorld.Z + val13.Z);
			}
			FName targetParameter = InitialTargetParameter;
			USkeletalMeshComponent targetWorldContext = meshComp;
			beforePlayCallback = (int handle) =>
			{
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				if (((UnrealObject)targetWorldContext).IsValid() && EffectSystem.Instance.IsValid(handle))
				{
					FVector item = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)targetWorldContext, targetWorld);
					EffectParameterNiagara parameter = new EffectParameterNiagara
					{
						UserParameterVector = new List<(FName, FVector)> { (targetParameter, item) }
					};
					EffectSystem.Instance.SetEffectParameterNiagara(handle, parameter);
				}
			};
		}
		int num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)owner, new Nullable(MathUtils.Instance.DefaultTransformDouble), text3, "[AnimNotifyEffect.K2_Notify]", skeletalMeshEffectContext, effectType, null, null, beforePlayCallback);
		EffectSystem.Instance.SetEffectNotRecord(num);
		AttachEffectAndSetupTransform(owner, num);
		return true;
	}

	private void AttachEffectAndSetupTransform(AActor outer, int effectHandle)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (effectHandle != 0 && EffectSystem.Instance.IsValid(effectHandle))
		{
			AttachEffectToSkill(outer, effectHandle);
			AttachEffectToSelfCentered(outer, effectHandle);
			SetupTransform(EffectSystem.Instance.GetEffectActor(effectHandle), outer);
			EffectSystem.Instance.ForceCheckPendingInit(effectHandle);
			SetupAttachTimeLengthTimer(effectHandle);
		}
	}

	private void SetupAttachTimeLengthTimer(int effectHandle)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (AttachTimeLength <= 0f)
		{
			return;
		}
		int num = (int)(AttachTimeLength * 1000f);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (EffectSystem.Instance.IsValid(effectHandle))
			{
				AActor? sureEffectActor = EffectSystem.Instance.GetSureEffectActor(effectHandle);
				if (sureEffectActor != null)
				{
					sureEffectActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				}
			}
		}), (float)num, (Stat)null, "AnimNotifyEffect.AttachTimeLength", true, 1f);
	}

	private bool GameplayTagsCheck(TsBaseCharacter outer)
	{
		CharacterActorComponent? characterActorComponent = outer.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent tagComp = (BaseTagComponent)obj;
		if (tagComp == null)
		{
			return true;
		}
		return TsAnimNotifyUtils.CheckTags(NeedAnyTag, PlayNeedTags, (int tagId) => tagComp.HasTag(tagId));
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
		baseSkillComponent.AttachEffectToSkill(effectHandle, type, ((UKuroEffectMakerAN)this).SocketName, WhenSkillEndEnableTime);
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
		if (((object)this).GetType() == typeof(AnimNotifyEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_PostChangeProperty"), StaticClass(), ref num, ref num2))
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
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		string stringPointer;
		if (propertyName == RenderConfig.UseSocketTransform)
		{
			UseSocketTransform = false;
			if (LastSkeletalMesh != null)
			{
				FTransformDouble val = ((USceneComponent)LastSkeletalMesh).D_GetSocketTransform(((UKuroEffectMakerAN)this).SocketName, (ERelativeTransformSpace)3);
				FVectorDouble location = val.GetLocation();
				((UKuroEffectMakerAN)this).Location = FVectorDouble.op_Implicit(ref location);
				FQuat rotation = val.GetRotation();
				((UKuroEffectMakerAN)this).Rotation = rotation.Rotator();
				((UKuroEffectMakerAN)this).Scale = val.GetScale3D();
			}
		}
		else if (propertyName == RenderConfig.UseClipboardTransform)
		{
			UseClipboardTransform = false;
			stringPointer = string.Empty;
			UKuroRenderingRuntimeBPPluginBPLibrary.ClipboardPaste_EditorOnly(ref stringPointer);
			string text = getSubString("Translation=(");
			FVector location2 = new FVector();
			bool flag = false;
			UKismetStringLibrary.Conv_StringToVector(text, ref location2, ref flag);
			if (flag)
			{
				((UKuroEffectMakerAN)this).Location = location2;
			}
			string text2 = getSubString("Rotation=(");
			FRotator rotation2 = new FRotator();
			UKismetStringLibrary.Conv_StringToRotator(text2, ref rotation2, ref flag);
			if (flag)
			{
				((UKuroEffectMakerAN)this).Rotation = rotation2;
			}
			string text3 = getSubString("Scale3D=(");
			FVector scale = ((UKuroEffectMakerAN)this).Scale;
			UKismetStringLibrary.Conv_StringToVector(text3, ref scale, ref flag);
			if (flag)
			{
				((UKuroEffectMakerAN)this).Scale = scale;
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
		if (((object)this).GetType() == typeof(AnimNotifyEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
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
		if (!string.IsNullOrEmpty(text))
		{
			return UBlueprintPathsLibrary.GetBaseFilename(text, true);
		}
		return "特效数据通知";
	}

	public void SetupTransform(OneOf<KuroEffectActorHandle, AActor> owner, AActor outer)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		FRotator rotation2;
		switch (LocationType)
		{
		case EAnimNotifyEffectLocationType.Normal:
			if (((UKuroEffectMakerAN)this).Attached)
			{
				owner.K2_AttachToComponent((USceneComponent?)(object)LastSkeletalMesh, ((UKuroEffectMakerAN)this).SocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				FVectorDouble val11 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Location);
				FVectorDouble val12 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Scale);
				rotation2 = ((UKuroEffectMakerAN)this).Rotation;
				FVector actorRightVector = FVectorDouble.op_Implicit(ref val12);
				owner.D_K2_SetActorRelativeTransform(new FTransformDouble(ref rotation2, ref val11, ref actorRightVector), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
			}
			else
			{
				FTransformDouble val13 = ((USceneComponent)LastSkeletalMesh).D_GetSocketTransform(((UKuroEffectMakerAN)this).SocketName, (ERelativeTransformSpace)0);
				FVectorDouble val14 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Location);
				FVectorDouble val6 = val13.TransformPosition(ref val14);
				rotation2 = ((UKuroEffectMakerAN)this).Rotation;
				FQuat val10 = rotation2.Quaternion();
				FQuat val15 = val13.TransformRotation(ref val10);
				rotation2 = val15.Rotator();
				owner.D_K2_SetActorLocationAndRotation(in val6, in rotation2, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				owner.D_SetActorScale3D(UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Scale));
			}
			break;
		case EAnimNotifyEffectLocationType.FloorPassBy:
		{
			FVectorDouble val8 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Location);
			FVectorDouble val9 = UKismetMathLibrary.Conv_VectorToVectorDouble(((UKuroEffectMakerAN)this).Scale);
			rotation2 = ((UKuroEffectMakerAN)this).Rotation;
			FVector actorRightVector = FVectorDouble.op_Implicit(ref val9);
			FTransformDouble transform = new FTransformDouble(ref rotation2, ref val8, ref actorRightVector);
			if (outer is TsBaseCharacter outer2)
			{
				TraceDetectClimbStep(outer2, transform);
			}
			else
			{
				if (TmpVector == null)
				{
					InitTraceInfo();
				}
				Vector? tmpVector2 = TmpVector;
				FVectorDouble val6 = ((USceneComponent)LastSkeletalMesh).D_GetRightVector();
				tmpVector2.FromUeVector(ref val6);
				Vector? socketLocation = SocketLocation;
				val6 = ((USceneComponent)LastSkeletalMesh).D_GetSocketLocation((!RightOrLeftFoot) ? (SocketNameLeftFoot ?? FName.NAME_None) : (SocketNameRightFoot ?? FName.NAME_None));
				socketLocation.FromUeVector(ref val6);
				UTraceLineElement lineTrace2 = LineTrace;
				((UTraceBaseElement)lineTrace2).WorldContextObject = (UObject)(object)outer;
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace2, (IVector)(object)SocketLocation);
				TmpVector.MultiplyEqual(100.0);
				TmpVector.AdditionEqual(SocketLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace2, (IVector)(object)TmpVector);
				((UTraceBaseElement)lineTrace2).SetDrawDebugTrace((EDrawDebugTrace)(DebugTrace ? 2 : 0));
				if (TraceElementCommon.Instance.LineTrace(lineTrace2, "AnimNotifyEffect"))
				{
					TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)lineTrace2).HitResult, 0, (IVector)(object)TmpVector);
					TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)lineTrace2).HitResult, 0, (IVector)(object)TmpVector2);
					TmpVector2.Multiply(1.0, TmpVector3);
					TmpVector3.AdditionEqual(TmpVector);
					val6 = TmpVector3.ToUeVector(false);
					transform.SetLocation(ref val6);
					MathUtils.Instance.LookRotationUpFirst(Vector.UpVectorProxy, TmpVector2, (object)TmpQuat);
					FQuat val10 = TmpQuat.ToUeQuat();
					transform.SetRotation(ref val10);
				}
			}
			owner.D_K2_SetActorTransform(in transform, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
			break;
		}
		case EAnimNotifyEffectLocationType.Raytrace:
		{
			if (TmpVector == null)
			{
				InitTraceInfo();
			}
			FTransformDouble val = ((USceneComponent)LastSkeletalMesh).D_GetSocketTransform(((UKuroEffectMakerAN)this).SocketName, (ERelativeTransformSpace)0);
			FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(TraceFrom);
			FVectorDouble val3 = UKismetMathLibrary.Conv_VectorToVectorDouble(TraceTo);
			FVectorDouble val4 = val.TransformPosition(ref val2);
			FVectorDouble val5 = val.TransformPosition(ref val3);
			UTraceLineElement lineTrace = LineTrace;
			((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)outer;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)val4);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)val5);
			((UTraceBaseElement)lineTrace).SetDrawDebugTrace((EDrawDebugTrace)(DebugTrace ? 2 : 0));
			if (TraceElementCommon.Instance.LineTrace(lineTrace, "AnimNotifyEffect"))
			{
				TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)lineTrace).HitResult, 0, (IVector)(object)TmpVector);
				TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)lineTrace).HitResult, 0, (IVector)(object)TmpVector2);
				Vector? tmpVector = TmpVector4;
				FVector actorRightVector = outer.GetActorRightVector();
				tmpVector.FromUeVector(ref actorRightVector);
				TmpVector2.CrossProduct(TmpVector4, TmpVector3);
				FVectorDouble val6 = TmpVector2.ToUeVector(false);
				FVectorDouble val7 = TmpVector3.ToUeVector(false);
				FRotator rotation = UKismetMathLibrary.D_MakeRotFromZX(ref val6, ref val7);
				owner.D_K2_SetActorLocationAndRotation(TmpVector.ToUeVector(false), in rotation, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				rotation2 = ((UKuroEffectMakerAN)this).Rotation;
				actorRightVector = ((UKuroEffectMakerAN)this).Location;
				FVector scale = ((UKuroEffectMakerAN)this).Scale;
				owner.K2_AddActorLocalTransform(new FTransform(ref rotation2, ref actorRightVector, ref scale), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
			}
			break;
		}
		}
	}

	private static void InitTraceInfo()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		TmpVector = Vector.Create();
		TmpVector2 = Vector.Create();
		TmpVector3 = Vector.Create();
		TmpVector4 = Vector.Create();
		TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		SocketLocation = Vector.Create();
		SocketNameLeftFoot = new FName("Bip001LFoot");
		SocketNameRightFoot = new FName("Bip001RFoot");
		UTraceLineElement val = new UTraceLineElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).bTraceComplex = true;
		((UTraceBaseElement)val).DrawTime = 5f;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		LineTrace = val;
	}

	protected bool TraceDetectClimbStep(TsBaseCharacter outer, FTransformDouble outTrans)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (TmpVector == null)
		{
			InitTraceInfo();
		}
		UTraceLineElement lineTrace = LineTrace;
		USkeletalMeshComponent mesh = ((ACharacter)outer).Mesh;
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)outer;
		Vector? socketLocation = SocketLocation;
		FVectorDouble val = ((USceneComponent)mesh).D_GetSocketLocation((!RightOrLeftFoot) ? (SocketNameLeftFoot ?? FName.NAME_None) : (SocketNameRightFoot ?? FName.NAME_None));
		socketLocation.FromUeVector(ref val);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)SocketLocation);
		outer.CharacterActorComponent.ActorForwardProxy.Multiply(100.0, TmpVector);
		TmpVector.AdditionEqual(SocketLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)TmpVector);
		((UTraceBaseElement)lineTrace).SetDrawDebugTrace((EDrawDebugTrace)(DebugTrace ? 2 : 0));
		FQuat val2;
		if (TraceElementCommon.Instance.LineTrace(lineTrace, "AnimNotifyEffect"))
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)lineTrace).HitResult, 0, (IVector)(object)TmpVector2);
			TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)lineTrace).HitResult, 0, (IVector)(object)TmpVector3);
			MathUtils.Instance.LookRotationUpFirst(Vector.UpVectorProxy, TmpVector3, (object)TmpQuat);
			val2 = TmpQuat.ToUeQuat();
			outTrans.SetRotation(ref val2);
			TmpVector3.MultiplyEqual(TmpVector3);
			TmpVector2.AdditionEqual(TmpVector3);
			val = TmpVector2.ToUeVector(false);
			outTrans.SetLocation(ref val);
			return true;
		}
		MathUtils.Instance.LookRotationUpFirst(Vector.UpVectorProxy, outer.CharacterActorComponent.ActorForwardProxy, (object)TmpQuat);
		val2 = TmpQuat.ToUeQuat();
		outTrans.SetRotation(ref val2);
		outer.CharacterActorComponent.ActorForwardProxy.Multiply(10.0, TmpVector3);
		SocketLocation.Addition(TmpVector3, TmpVector2);
		val = TmpVector2.ToUeVector(false);
		outTrans.SetLocation(ref val);
		return false;
	}

	private bool IsDisablePostProcess(USkeletalMeshComponent meshComp)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		if (CreatureModel.Instance == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "TsBaseCharacter Approach in Editor.", new ReadOnlySpan<(string, object)>(("owner", (object)owner)));
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(((TsBaseCharacter)(object)owner).EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		if (CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityById))
		{
			return false;
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		TmpVector = null;
		TmpVector2 = null;
		TmpVector3 = null;
		TmpVector4 = null;
		TmpQuat = null;
		SocketLocation = null;
		SocketNameLeftFoot = null;
		SocketNameRightFoot = null;
		LineTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		TmpVector = null;
		TmpVector2 = null;
		TmpVector3 = null;
		TmpVector4 = null;
		TmpQuat = null;
		SocketLocation = null;
		SocketNameLeftFoot = null;
		SocketNameRightFoot = null;
		LineTrace = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyEffect.AnimNotifyEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_ValidateAssets_Implementation(__K2_ValidateAssets_FunctionParams* __Params)
	{
		((__K2_ValidateAssets_FunctionParams)__Params).__Result = K2_ValidateAssets_Implementation();
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_K2_PostChangeProperty_Implementation(__K2_PostChangeProperty_FunctionParams* __Params)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((__K2_PostChangeProperty_FunctionParams)__Params).__Result = K2_PostChangeProperty_Implementation(((__K2_PostChangeProperty_FunctionParams)__Params).PropertyName);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
