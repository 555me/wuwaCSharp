using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Monster.Common;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateLevitationTracking.TsAnimNotifyStateLevitationTracking_C")]
public class TsAnimNotifyStateLevitationTracking : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const float VirtualTargetDistance = 1000f;

	private const float RemainingProgressTolerance = 1E-05f;

	private const bool IsDebugLogEnabled = false;

	private readonly Dictionary<int, LevitationTrackingParams> ParamsMap = new Dictionary<int, LevitationTrackingParams>();

	private readonly Quat TmpGravity = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpGravityInverse = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpDirection = Vector.Create();

	private readonly Rotator TmpRotation = Rotator.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Rotator TmpDesiredRotation = Rotator.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateLevitationTracking.TsAnimNotifyStateLevitationTracking_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_启用浮空Override;

	private static int __PropertyOffset_OverrideConfig;

	private SMonsterLevitationConfig? _OverrideConfig;

	private static int __PropertyOffset_OverrideConfigId;

	private static int __PropertyOffset_目标Socket;

	private static int __PropertyOffset_标准旋转速度;

	private static int __PropertyOffset_是否平滑旋转;

	private static int __PropertyOffset_旋转进度曲线;

	private static int __PropertyOffset_旋转速度曲线;

	private static int __PropertyOffset_停止旋转阈值;

	private static int __PropertyOffset_继续旋转阈值;

	private static int __PropertyOffset_俯仰下限;

	private static int __PropertyOffset_俯仰上限;

	private static int __PropertyOffset_移动速度曲线;

	private static int __PropertyOffset_标准移动速度;

	private static int __PropertyOffset_旋转追踪目标;

	private static int __PropertyOffset_旋转追踪停止TagList;

	private FGameplayTagContainer? _旋转追踪停止TagList;

	private static int __PropertyOffset_停止追踪距离;

	private static int __PropertyOffset_忽略双方半径;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 启用浮空Override
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用浮空Override);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用浮空Override) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SMonsterLevitationConfig OverrideConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverrideConfig ?? (_OverrideConfig = new SMonsterLevitationConfig(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMonsterLevitationConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OverrideConfig, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int OverrideConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideConfigId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 目标Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Socket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 标准旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准旋转速度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否平滑旋转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否平滑旋转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否平滑旋转) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 旋转进度曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转进度曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转进度曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 旋转速度曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 停止旋转阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止旋转阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止旋转阈值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 继续旋转阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继续旋转阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继续旋转阈值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 俯仰下限
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_俯仰下限);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_俯仰下限) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 俯仰上限
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_俯仰上限);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_俯仰上限) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 移动速度曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 标准移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准移动速度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 旋转追踪目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转追踪目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转追踪目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer 旋转追踪停止TagList
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _旋转追踪停止TagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_旋转追踪停止TagList, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_旋转追踪停止TagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_旋转追踪停止TagList, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 停止追踪距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止追踪距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止追踪距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 忽略双方半径
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略双方半径);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略双方半径) = value;
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateLevitationTracking) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		if (((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter)
		{
			CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			if (characterActorComponent != null)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (entity != null && ((ObjectBase)entity).Valid && animation != null)
				{
					Entity entity2 = ((EntityComponent)characterActorComponent).Entity;
					CharacterSkillComponent component = entity2.GetComponent<CharacterSkillComponent>();
					if (component == null || !((EntityComponent)component).Valid || component.IsSkillMontageInvalid(((UnrealUObject)animation).GetName()))
					{
						return false;
					}
					if (!ValidateConfig(characterActorComponent, animation, totalDuration))
					{
						return false;
					}
					if (ParamsMap.Remove(((ObjectBase)entity2).Id, out LevitationTrackingParams value))
					{
						FinishState(entity2, meshComp, value, tsBaseCharacter);
					}
					LevitationTrackingParams levitationTrackingParams = new LevitationTrackingParams
					{
						Duration = totalDuration,
						StopTags = GameplayTagUtils.ConvertFromUeContainer(旋转追踪停止TagList)
					};
					if (!TryBeginMovement(levitationTrackingParams, tsBaseCharacter, characterActorComponent))
					{
						return false;
					}
					BaseTagComponent component2 = entity2.GetComponent<BaseTagComponent>();
					ABP_MonsterLevitationCommon_C anim = meshComp.GetAnimInstance() as ABP_MonsterLevitationCommon_C;
					AcquireResources(levitationTrackingParams, characterActorComponent, animation, anim, component2);
					RefreshGravity(characterActorComponent);
					levitationTrackingParams.LogicPitch = ReadHandoverPitch(characterActorComponent);
					bool hasTarget = ReadTarget(levitationTrackingParams, characterActorComponent, component);
					float yaw = UpdateFacing(levitationTrackingParams, characterActorComponent);
					InitializePhase(levitationTrackingParams, hasTarget);
					FromGravityLocationRotation(levitationTrackingParams.LogicPitch, yaw, TmpDirection);
					TmpDirection.Multiply(1000.0, levitationTrackingParams.Target);
					levitationTrackingParams.Target.AdditionEqual(characterActorComponent.ActorLocationProxy);
					ParamsMap.Add(((ObjectBase)entity2).Id, levitationTrackingParams);
					component.SetRotateTarget(levitationTrackingParams.Target, ESkillRotateType.Location);
					component.SetSkillCanRotate(isRotate: true);
					component.SetSkillRotateToTarget(isRotate: true, useRotateOffset: false, 0f);
					component.SetSkillRotateSpeed(是否平滑旋转 ? 标准旋转速度 : GetRotateSpeed(levitationTrackingParams));
					return true;
				}
			}
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateLevitationTracking) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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
		if (((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter)
		{
			CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			if (characterActorComponent != null)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (entity != null && ((ObjectBase)entity).Valid && ParamsMap.TryGetValue(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id, out LevitationTrackingParams value))
				{
					Entity entity2 = ((EntityComponent)characterActorComponent).Entity;
					CharacterSkillComponent component = entity2.GetComponent<CharacterSkillComponent>();
					if (component == null || !((EntityComponent)component).Valid || animation == null || component.IsSkillMontageInvalid(((UnrealUObject)animation).GetName()) || (value.PreviousMovementMode != null && !characterActorComponent.IsMoveAutonomousProxy))
					{
						ParamsMap.Remove(((ObjectBase)entity2).Id);
						FinishState(entity2, meshComp, value, tsBaseCharacter);
						return false;
					}
					if (value.PreviousMovementMode != null && !value.HadChangeMovementModeInAnimNotifyStateActive && !IsExternallyDrivenMode(characterActorComponent.MoveComp?.CharacterMovement))
					{
						value.HadChangeMovementModeInAnimNotifyStateActive = true;
						ReleaseRootMotion(value);
						Log.Instance.Info((ELogModule)85, (ELogAuthor)104, "三轴追踪期间修改了移动状态", default(ReadOnlySpan<(string, object)>));
					}
					if (!float.IsFinite(frameDeltaTime) || frameDeltaTime <= 0f)
					{
						return false;
					}
					BaseTagComponent component2 = entity2.GetComponent<BaseTagComponent>();
					RefreshGravity(characterActorComponent);
					bool hasTarget = ReadTarget(value, characterActorComponent, component);
					UpdateFacing(value, characterActorComponent);
					EvaluatePhase(value, characterActorComponent, component2, hasTarget);
					Vector val = ((value.TrackingPhase == ELevitationTrackingPhase.Tracking) ? value.TargetDirection : value.LockedDirection);
					ToGravityLocationRotation(val, TmpDesiredRotation);
					UpdateAnglePause(value, val);
					float num = ComputeRotationSpeed(value, val, frameDeltaTime);
					StepLogicPitch(value, num, frameDeltaTime);
					float actorLocalYaw = UpdateFacing(value, characterActorComponent);
					WriteRotateCommand(value, characterActorComponent, actorLocalYaw);
					component.SetSkillRotateSpeed(num);
					MoveAlongFacing(value, characterActorComponent, frameDeltaTime);
					value.Elapsed += frameDeltaTime;
					return true;
				}
			}
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateLevitationTracking) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter)
		{
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val != null)
			{
				if (!ParamsMap.Remove(((ObjectBase)val).Id, out LevitationTrackingParams value))
				{
					return false;
				}
				FinishState(val, meshComp, value, tsBaseCharacter);
				return true;
			}
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateLevitationTracking) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "浮空三轴追踪";
	}

	private bool ValidateConfig(CharacterActorComponent actor, UAnimSequenceBase animation, float totalDuration)
	{
		if (!float.IsFinite(totalDuration) || totalDuration <= 0f || !float.IsFinite(标准旋转速度) || 标准旋转速度 < 0f || !float.IsFinite(标准移动速度) || 标准移动速度 < 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("Actor", actor.Owner);
			buffer[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer[2] = ("TotalDuration", totalDuration);
			buffer[3] = ("标准旋转速度", 标准旋转速度);
			buffer[4] = ("标准移动速度", 标准移动速度);
			instance.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪配置非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (启用浮空Override && ((UnrealScriptStructProxy)(object)OverrideConfig == (UnrealScriptStructProxy)null || OverrideConfigId <= 0))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", actor.Owner);
			buffer2[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer2[2] = ("OverrideConfigId", OverrideConfigId);
			instance2.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪开启了浮空Override但配置为空或Id非法", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (俯仰下限 > 俯仰上限)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("Actor", actor.Owner);
			buffer3[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer3[2] = ("PitchMin", 俯仰下限);
			buffer3[3] = ("PitchMax", 俯仰上限);
			instance3.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪俯仰下限大于俯仰上限", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (停止旋转阈值 > 0f && 继续旋转阈值 <= 停止旋转阈值)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("Actor", actor.Owner);
			buffer4[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer4[2] = ("PauseThreshold", 停止旋转阈值);
			buffer4[3] = ("ResumeThreshold", 继续旋转阈值);
			instance4.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪继续旋转阈值不大于停止旋转阈值，阈值不生效", (ReadOnlySpan<(string, object)>)buffer4);
		}
		if (启用浮空Override && (俯仰下限 < OverrideConfig.PitchLimitMin || 俯仰上限 > OverrideConfig.PitchLimitMax))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer5 = default;
			buffer5[0] = ("Actor", actor.Owner);
			buffer5[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer5[2] = ("PitchMin", 俯仰下限);
			buffer5[3] = ("PitchMax", 俯仰上限);
			buffer5[4] = ("ConfigPitchMin", OverrideConfig.PitchLimitMin);
			buffer5[5] = ("ConfigPitchMax", OverrideConfig.PitchLimitMax);
			instance5.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪俯仰范围超出浮空配置，移动与模型俯仰会不一致", (ReadOnlySpan<(string, object)>)buffer5);
		}
		return true;
	}

	private void FinishState(Entity entity, USkeletalMeshComponent meshComp, LevitationTrackingParams state, TsBaseCharacter character)
	{
		CharacterSkillComponent component = entity.GetComponent<CharacterSkillComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetSkillCanRotate(isRotate: false);
			component.SetRotateTarget((string?)null, ESkillRotateType.None);
		}
		if (state.IsPitchTagHeld)
		{
			entity.GetComponent<BaseTagComponent>()?.TagContainer.UpdateExactTag(ETagChannel.Anim, MonsterDefine.LevitationPitchTrackingTagId, -1);
			state.IsPitchTagHeld = false;
		}
		if (state.IsOverrideHeld)
		{
			if (meshComp.GetAnimInstance() is ABP_MonsterLevitationCommon_C aBP_MonsterLevitationCommon_C)
			{
				aBP_MonsterLevitationCommon_C.RemoveOverrideLevitationConfig(OverrideConfigId);
			}
			state.IsOverrideHeld = false;
		}
		ReleaseRootMotion(state);
		if (state.PreviousMovementMode != null && !state.HadChangeMovementModeInAnimNotifyStateActive && IsExternallyDrivenMode(((ACharacter)character).CharacterMovement))
		{
			character.KuroSetMovementMode(state.PreviousMovementMode);
		}
	}

	private void AcquireResources(LevitationTrackingParams state, CharacterActorComponent actor, UAnimSequenceBase animation, ABP_MonsterLevitationCommon_C? anim, BaseTagComponent? tags)
	{
		if (tags != null)
		{
			tags.TagContainer.UpdateExactTag(ETagChannel.Anim, MonsterDefine.LevitationPitchTrackingTagId, 1);
			state.IsPitchTagHeld = true;
		}
		if (anim == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", actor.Owner);
			buffer[1] = ("Animation", ((UnrealUObject)animation).GetName());
			instance.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪的动画蓝图不是浮空ABP，俯仰不会显示", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (启用浮空Override)
		{
			anim.SetOverrideLevitationConfig(OverrideConfig, OverrideConfigId);
			state.IsOverrideHeld = true;
		}
		else if (!anim.正在漂浮)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", actor.Owner);
			buffer2[1] = ("Animation", ((UnrealUObject)animation).GetName());
			instance2.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪未开启浮空Override且不在漂浮状态，俯仰不会显示", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private static bool IsExternallyDrivenMode(UCharacterMovementComponent? movement)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (movement != null && movement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return movement.CustomMovementMode == 50;
		}
		return false;
	}

	private bool TryBeginMovement(LevitationTrackingParams state, TsBaseCharacter character, CharacterActorComponent actor)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!actor.IsMoveAutonomousProxy || 标准移动速度 <= 0f)
		{
			return true;
		}
		UCharacterMovementComponent val = actor.MoveComp?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		UAnimInstance val2 = ((EntityComponent)actor).Entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (val2 == null)
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)104, "浮空三轴追踪缺少主动画实例，无法屏蔽RootMotion", new ReadOnlySpan<(string, object)>(("Actor", (object)actor.Owner)));
			return false;
		}
		state.PreviousMovementMode = new SetMovementModeInfo
		{
			Mode = TEnumAsByte<EMovementMode>.op_Implicit(val.MovementMode),
			CustomMode = val.CustomMovementMode,
			Context = "TsAnimNotifyStateLevitationTracking"
		};
		character.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 50,
			Context = "TsAnimNotifyStateLevitationTracking"
		});
		ERootMotionMode val3 = TEnumAsByte<ERootMotionMode>.op_Implicit(val2.RootMotionMode);
		if ((int)val3 != 1)
		{
			state.PreviousRootMotion = (val2, val3);
			val2.SetRootMotionMode((ERootMotionMode)1);
		}
		return true;
	}

	private static void ReleaseRootMotion(LevitationTrackingParams state)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		(UAnimInstance, ERootMotionMode)? previousRootMotion = state.PreviousRootMotion;
		if (previousRootMotion.HasValue)
		{
			(UAnimInstance, ERootMotionMode) valueOrDefault = previousRootMotion.GetValueOrDefault();
			state.PreviousRootMotion = null;
			if (((UnrealObject)valueOrDefault.Item1).IsValid() && valueOrDefault.Item1.RootMotionMode == TEnumAsByte<ERootMotionMode>.op_Implicit((ERootMotionMode)1))
			{
				valueOrDefault.Item1.ConsumeExtractedRootMotion(1f);
				valueOrDefault.Item1.SetRootMotionMode(valueOrDefault.Item2);
			}
		}
	}

	private float ReadHandoverPitch(CharacterActorComponent actor)
	{
		BaseMoveComponent? moveComp = actor.MoveComp;
		if (moveComp == null || !moveComp.TryGetRecentLevitationTargetRotation(TmpRotation))
		{
			return 0f;
		}
		TmpRotation.Vector(TmpDirection);
		ToGravityLocationRotation(TmpDirection, TmpRotation);
		return Math.Clamp(TmpRotation.Pitch, 俯仰下限, 俯仰上限);
	}

	private bool ReadTarget(LevitationTrackingParams state, CharacterActorComponent actor, CharacterSkillComponent skill)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle skillTargetForAns = skill.GetSkillTargetForAns();
		if (skillTargetForAns != null && skillTargetForAns.Valid)
		{
			WorldEntity? entity = skillTargetForAns.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				FName val = 目标Socket;
				string text;
				if (!val.IsNone())
				{
					val = 目标Socket;
					text = ((object)val/*cast due to constrained. prefix*/).ToString();
				}
				else
				{
					text = skill.SkillTargetSocket;
				}
				string text2 = text;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "HitCase";
				}
				Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform((Entity)(object)skillTargetForAns.Entity, text2, (ERelativeTransformSpace)0, "浮空三轴追踪", ESocketTransformDefault.BaseActor);
				if (!targetSocketTransform.HasValue)
				{
					return false;
				}
				Vector tmpVector = TmpVector;
				FTransformDouble value = targetSocketTransform.Value;
				FVectorDouble location = value.GetLocation();
				tmpVector.FromUeVector(ref location);
				TmpVector.Subtraction(actor.ActorLocationProxy, state.TargetDirection);
				state.TargetDistance = (float)state.TargetDirection.Size();
				state.TargetRadius = ((Entity)skillTargetForAns.Entity).GetComponent<BaseActorComponent>()?.ScaledRadius ?? 0f;
				return state.TargetDirection.Normalize(9.99999993922529E-09);
			}
		}
		return false;
	}

	private float UpdateFacing(LevitationTrackingParams state, CharacterActorComponent actor)
	{
		ToGravityLocationRotation(actor.ActorForwardProxy, TmpRotation);
		float yaw = TmpRotation.Yaw;
		FromGravityLocationRotation(state.LogicPitch, yaw, state.Facing);
		return yaw;
	}

	private void InitializePhase(LevitationTrackingParams state, bool hasTarget)
	{
		if (!旋转追踪目标)
		{
			state.TrackingPhase = ELevitationTrackingPhase.Locked;
			state.LockReason = ELevitationLockReason.BeginOnce;
			state.LockedDirection.DeepCopy(hasTarget ? state.TargetDirection : state.Facing);
		}
		else
		{
			state.TrackingPhase = ELevitationTrackingPhase.Tracking;
		}
	}

	private void EvaluatePhase(LevitationTrackingParams state, CharacterActorComponent actor, BaseTagComponent? tagComp, bool hasTarget)
	{
		ELevitationLockReason lockReason = state.LockReason;
		if ((uint)(lockReason - 3) > 1u)
		{
			float num = (忽略双方半径 ? 停止追踪距离 : (停止追踪距离 + actor.ScaledRadius + state.TargetRadius));
			if (hasTarget && state.TargetDistance <= num)
			{
				Lock(state, actor, ELevitationLockReason.Distance);
			}
			else if (state.StopTags.Count > 0 && tagComp != null && tagComp.HasAnyTag(state.StopTags))
			{
				Lock(state, actor, ELevitationLockReason.Tag);
			}
			else if (!hasTarget)
			{
				Lock(state, actor, ELevitationLockReason.LostTarget);
			}
			else if (state.TrackingPhase == ELevitationTrackingPhase.Locked)
			{
				state.TrackingPhase = ELevitationTrackingPhase.Tracking;
				state.LockReason = ELevitationLockReason.None;
			}
		}
	}

	private void Lock(LevitationTrackingParams state, CharacterActorComponent actor, ELevitationLockReason reason)
	{
		if (state.TrackingPhase != ELevitationTrackingPhase.Locked)
		{
			state.LockedDirection.DeepCopy(state.Facing);
			state.TrackingPhase = ELevitationTrackingPhase.Locked;
		}
		if (state.LockReason != reason)
		{
			state.LockReason = reason;
		}
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	private static void LogDebug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	private void UpdateAnglePause(LevitationTrackingParams state, Vector desiredDirection)
	{
		bool flag = 停止旋转阈值 > 0f && 继续旋转阈值 > 停止旋转阈值;
		if (state.TrackingPhase != ELevitationTrackingPhase.Tracking || !flag)
		{
			state.IsAnglePaused = false;
			return;
		}
		float angleDegrees = GetAngleDegrees(state.Facing, desiredDirection);
		if (state.IsAnglePaused)
		{
			if (angleDegrees >= 继续旋转阈值)
			{
				state.IsAnglePaused = false;
			}
		}
		else if (angleDegrees < 停止旋转阈值)
		{
			state.IsAnglePaused = true;
		}
	}

	private void StepLogicPitch(LevitationTrackingParams state, float rotateSpeed, float delta)
	{
		if (!state.IsAnglePaused)
		{
			float num = Math.Clamp(TmpDesiredRotation.Pitch, 俯仰下限, 俯仰上限);
			float num2 = rotateSpeed * delta;
			state.LogicPitch += Math.Clamp(num - state.LogicPitch, 0f - num2, num2);
		}
	}

	private void WriteRotateCommand(LevitationTrackingParams state, CharacterActorComponent actor, float actorLocalYaw)
	{
		float yaw = (state.IsAnglePaused ? actorLocalYaw : TmpDesiredRotation.Yaw);
		FromGravityLocationRotation(state.LogicPitch, yaw, TmpDirection);
		TmpDirection.Multiply(1000.0, state.Target);
		state.Target.AdditionEqual(actor.ActorLocationProxy);
	}

	private void MoveAlongFacing(LevitationTrackingParams state, CharacterActorComponent actor, float delta)
	{
		if (state.PreviousMovementMode != null)
		{
			float moveSpeed = GetMoveSpeed(state);
			if (!(moveSpeed <= 0f))
			{
				state.Facing.Multiply((double)(moveSpeed * delta), TmpVector);
				actor.MoveComp?.MoveCharacter(TmpVector, delta, "TsAnimNotifyStateLevitationTracking");
			}
		}
	}

	private static float GetAngleDegrees(Vector from, Vector to)
	{
		return (float)(Math.Acos(Math.Clamp(from.DotProduct(to), -1.0, 1.0)) * 57.295780181884766);
	}

	private float ComputeRotationSpeed(LevitationTrackingParams state, Vector desiredDirection, float delta)
	{
		if (!是否平滑旋转)
		{
			return GetRotateSpeed(state);
		}
		float rotateProgress = GetRotateProgress(state, state.Elapsed);
		float rotateProgress2 = GetRotateProgress(state, state.Elapsed + delta);
		float num = 1f - rotateProgress;
		float num2 = ((num <= 1E-05f) ? 1f : Math.Clamp((rotateProgress2 - rotateProgress) / num, 0f, 1f));
		return Math.Clamp(GetAngleDegrees(state.Facing, desiredDirection) * num2 / delta, 0f, 标准旋转速度);
	}

	private float GetRotateProgress(LevitationTrackingParams state, float time)
	{
		UCurveFloat? val = 旋转进度曲线;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return Math.Clamp(time / state.Duration, 0f, 1f);
		}
		return 旋转进度曲线.GetFloatValue(time);
	}

	private float GetRotateSpeed(LevitationTrackingParams state)
	{
		return 标准旋转速度 * EvaluateSpeedScale(旋转速度曲线, state.Elapsed);
	}

	private float GetMoveSpeed(LevitationTrackingParams state)
	{
		return 标准移动速度 * EvaluateSpeedScale(移动速度曲线, state.Elapsed);
	}

	private static float EvaluateSpeedScale(UCurveFloat? curve, float time)
	{
		if (curve == null || !((UnrealObject)curve).IsValid())
		{
			return 1f;
		}
		return Math.Max(0f, curve.GetFloatValue(time));
	}

	private void RefreshGravity(CharacterActorComponent actor)
	{
		GravityUtils.Instance.GetBaseQuatInGravityForActor(actor, TmpGravity);
		TmpGravity.Inverse(TmpGravityInverse);
	}

	private void ToGravityLocationRotation(Vector worldDirection, Rotator outLocationRotation)
	{
		TmpGravityInverse.RotateVector(worldDirection, TmpDirection);
		TmpDirection.ToOrientationRotator((IRotator)(object)outLocationRotation);
	}

	private void FromGravityLocationRotation(float pitch, float yaw, Vector outWorldDirection)
	{
		TmpRotation.Set(pitch, yaw, 0f);
		TmpRotation.Vector(TmpDirection);
		TmpGravity.RotateVector(TmpDirection, outWorldDirection);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateLevitationTracking.TsAnimNotifyStateLevitationTracking_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateLevitationTracking()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateLevitationTracking(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateLevitationTracking(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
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

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
