using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSwitchConcomitantToSlot.TsAnimNotifyStateSwitchConcomitantToSlot_C")]
public class TsAnimNotifyStateSwitchConcomitantToSlot : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private enum EContextState
	{
		Driving,
		Interrupted,
		OwnerDisabled
	}

	private class SwitchConcomitantToSlotContext
	{
		public readonly Entity OwnerEntity;

		public readonly string AnimationName;

		public readonly int SourceSkillId;

		public readonly float TotalDuration;

		public readonly Entity Entity;

		public readonly CharacterActorComponent ActorComp;

		public readonly FTransformDouble StartWorldTransform;

		public readonly FTransformDouble SlotTransform;

		public readonly float EffectiveBlendTime;

		public readonly float CurveMinTime;

		public readonly float CurveDuration;

		public readonly float EffectiveCurveDuration;

		public readonly bool OriginalAbsoluteLocation;

		public readonly bool OriginalAbsoluteRotation;

		public readonly bool OriginalAbsoluteScale;

		public readonly bool OriginalCollisionEnabled;

		public float ElapsedTime;

		public int? CollisionDisableHandle;

		public int? MovementTickDisableHandle;

		public Action<int, int>? InterruptSkillCallback;

		public Action<bool>? OwnerActiveChangedCallback;

		public EContextState State;

		public bool Attached;

		public FTransform AttachedRelativeTransform;

		public SwitchConcomitantToSlotContext(Entity ownerEntity, string animationName, int sourceSkillId, float totalDuration, Entity entity, CharacterActorComponent actorComp, FTransformDouble startWorldTransform, FTransformDouble slotTransform, float effectiveBlendTime, float curveMinTime, float curveDuration, float effectiveCurveDuration, bool originalAbsoluteLocation, bool originalAbsoluteRotation, bool originalAbsoluteScale, bool originalCollisionEnabled)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			OwnerEntity = ownerEntity;
			AnimationName = animationName;
			SourceSkillId = sourceSkillId;
			TotalDuration = totalDuration;
			Entity = entity;
			ActorComp = actorComp;
			StartWorldTransform = startWorldTransform;
			SlotTransform = slotTransform;
			EffectiveBlendTime = effectiveBlendTime;
			CurveMinTime = curveMinTime;
			CurveDuration = curveDuration;
			EffectiveCurveDuration = effectiveCurveDuration;
			OriginalAbsoluteLocation = originalAbsoluteLocation;
			OriginalAbsoluteRotation = originalAbsoluteRotation;
			OriginalAbsoluteScale = originalAbsoluteScale;
			OriginalCollisionEnabled = originalCollisionEnabled;
		}
	}

	private const string TRANSFORM_CONTEXT = "TsAnimNotifyStateSwitchConcomitantToSlot";

	private const double INSTANT_ATTACH_HIDE_DISTANCE = 100.0;

	private readonly Dictionary<USkeletalMeshComponent, SwitchConcomitantToSlotContext> ContextMap = new Dictionary<USkeletalMeshComponent, SwitchConcomitantToSlotContext>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSwitchConcomitantToSlot.TsAnimNotifyStateSwitchConcomitantToSlot_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SummonCfgId;

	private static int __PropertyOffset_EnableEntity;

	private static int __PropertyOffset_SwitchToSlotName;

	private static int __PropertyOffset_SlotTransform;

	private FEulerTransform? _SlotTransform;

	private static int __PropertyOffset_IsSmoothTransition;

	private static int __PropertyOffset_UseCurveMode;

	private static int __PropertyOffset_BlendTime;

	private static int __PropertyOffset_MoveCurve;

	private static int __PropertyOffset_FollowSlotRotation;

	private static int __PropertyOffset_FollowOwnerActive;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SummonCfgId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonCfgId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonCfgId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableEntity
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEntity);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEntity) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName SwitchToSlotName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwitchToSlotName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwitchToSlotName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FEulerTransform SlotTransform
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FEulerTransform obj = _SlotTransform;
			if (obj == null)
			{
				FEulerTransform val = new FEulerTransform(((UnrealObject)this).NativePtr + __PropertyOffset_SlotTransform, (UnrealObject)(object)this);
				FEulerTransform val2 = val;
				_SlotTransform = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FEulerTransform.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SlotTransform, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsSmoothTransition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSmoothTransition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSmoothTransition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseCurveMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCurveMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCurveMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? MoveCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveCurve), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FollowSlotRotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSlotRotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSlotRotation) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FollowOwnerActive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOwnerActive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOwnerActive) = value;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSwitchConcomitantToSlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		((UAnimNotifyState)this).bRestartWithReplay = true;
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", (owner != null) ? ((UnrealUObject)owner).GetName() : null);
			buffer[1] = ("Animation", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
			instance.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，Owner不是TsBaseCharacter", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null || !((ObjectBase)val).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Owner", ((UnrealUObject)tsBaseCharacter).GetName());
			buffer2[1] = ("Animation", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
			instance2.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，召唤者Entity无效", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (ContextMap.TryGetValue(meshComp, out SwitchConcomitantToSlotContext value))
		{
			if (value.State == EContextState.Driving)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
				buffer3[1] = ("OldConcomitantEntityId", ((ObjectBase)value.Entity).Id);
				instance3.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin发现未释放的旧上下文，先执行清理", (ReadOnlySpan<(string, object)>)buffer3);
			}
			ReleaseContext(meshComp, value, "BeginReplace");
		}
		if (FollowOwnerActive && !val.Active)
		{
			return false;
		}
		if (SummonCfgId <= 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
			buffer4[1] = ("SummonCfgId", SummonCfgId);
			instance4.Error((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，伴生物ID不合法", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		if (!ConfigSummonCfgById.GetConfig(SummonCfgId, true).HasValue)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
			buffer5[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
			buffer5[1] = ("SummonCfgId", SummonCfgId);
			instance5.Error((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，z.召唤表不存在对应配置", (ReadOnlySpan<(string, object)>)buffer5);
			return false;
		}
		if (SwitchToSlotName == FName.op_Implicit((string)null) || !((USceneComponent)meshComp).DoesSocketExist(SwitchToSlotName))
		{
			Log instance6 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer6 = default;
			buffer6[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
			buffer6[1] = ("SocketName", ((object)SwitchToSlotName/*cast due to constrained. prefix*/).ToString());
			buffer6[2] = ("MeshComp", ((UnrealUObject)meshComp).GetName());
			instance6.Error((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，目标骨骼或Socket不存在", (ReadOnlySpan<(string, object)>)buffer6);
			return false;
		}
		WorldEntity worldEntity = SummonedEntityUtil.GetConcomitantByConfigId(val, SummonCfgId)?.Entity;
		CharacterActorComponent characterActorComponent2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActorComponent>() : null);
		string text;
		int valueOrDefault;
		SwitchConcomitantToSlotContext context;
		if (worldEntity != null && ((ObjectBase)worldEntity).Valid && characterActorComponent2 != null && ((EntityComponent)characterActorComponent2).Valid)
		{
			TsBaseCharacter actor = characterActorComponent2.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				bool actorEnableCollision = ((AActor)characterActorComponent2.Actor).GetActorEnableCollision();
				bool actorWasVisible = ((Entity)worldEntity).Active && !((Entity)worldEntity).HasDisableKey((EEntityDisableKey)2) && !((AActor)characterActorComponent2.Actor).bHidden && (characterActorComponent2.DisableActorHandle?.Empty ?? false);
				if (EnableEntity)
				{
					CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: true, "TsAnimNotifyStateSwitchConcomitantToSlot.SetEntityEnable", sync: true);
				}
				FTransformDouble val2 = ((AActor)characterActorComponent2.Actor).D_GetTransform();
				FEulerTransform slotTransform = SlotTransform;
				FRotator rotation = slotTransform.Rotation;
				FVector location = slotTransform.Location;
				FVectorDouble val3 = FVectorDouble.op_Implicit(ref location);
				FVector scale = slotTransform.Scale;
				FTransformDouble val4 = new FTransformDouble(ref rotation, ref val3, ref scale);
				USkeletalMeshComponent skeletalMesh = characterActorComponent2.SkeletalMesh;
				if (FollowSlotRotation && skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid())
				{
					FQuat val5 = val2.Rotation.Inverse();
					FTransformDouble val6 = ((USceneComponent)skeletalMesh).D_K2_GetComponentToWorld();
					FQuat val7 = (ref val5) * (ref val6.Rotation);
					ref FQuat rotation2 = ref val4.Rotation;
					val5 = val7.Inverse();
					FQuat val8 = (ref rotation2) * (ref val5);
					val4 = new FTransformDouble(ref val8, ref val4.Translation, ref val4.Scale3D);
				}
				float effectiveBlendTime = Math.Min(BlendTime, totalDuration);
				float num = 0f;
				float num2 = 0f;
				if (UseCurveMode)
				{
					UCurveFloat? moveCurve = MoveCurve;
					if (moveCurve != null && ((UnrealObject)moveCurve).IsValid())
					{
						((UCurveBase)MoveCurve).GetTimeRange(ref num, ref num2);
					}
				}
				float num3 = Math.Max(0f, num2 - num);
				float effectiveCurveDuration = Math.Min(num3, totalDuration);
				text = ((animation != null) ? ((UnrealUObject)animation).GetName() : null) ?? string.Empty;
				valueOrDefault = (val.GetComponent<BaseSkillComponent>()?.MontageComp?.GetMontageInfo(text)?.SkillId).GetValueOrDefault();
				FTransformDouble startWorldTransform = val2;
				FTransformDouble slotTransform2 = val4;
				float curveMinTime = num;
				USceneComponent rootComponent = ((AActor)characterActorComponent2.Actor).RootComponent;
				bool originalAbsoluteLocation = rootComponent != null && rootComponent.bAbsoluteLocation;
				USceneComponent rootComponent2 = ((AActor)characterActorComponent2.Actor).RootComponent;
				bool originalAbsoluteRotation = rootComponent2 != null && rootComponent2.bAbsoluteRotation;
				USceneComponent rootComponent3 = ((AActor)characterActorComponent2.Actor).RootComponent;
				context = new SwitchConcomitantToSlotContext(val, text, valueOrDefault, totalDuration, (Entity)(object)worldEntity, characterActorComponent2, startWorldTransform, slotTransform2, effectiveBlendTime, curveMinTime, num3, effectiveCurveDuration, originalAbsoluteLocation, originalAbsoluteRotation, rootComponent3 != null && rootComponent3.bAbsoluteScale, actorEnableCollision);
				context.CollisionDisableHandle = characterActorComponent2.DisableCollision("TsAnimNotifyStateSwitchConcomitantToSlot.K2_NotifyBegin");
				SwitchConcomitantToSlotContext switchConcomitantToSlotContext = context;
				UeMovementTickManageComponent component = ((Entity)worldEntity).GetComponent<UeMovementTickManageComponent>();
				switchConcomitantToSlotContext.MovementTickDisableHandle = ((component != null) ? new int?(((EntityComponent)component).Disable("TsAnimNotifyStateSwitchConcomitantToSlot")) : ((int?)null));
				ContextMap[meshComp] = context;
				if (valueOrDefault > 0)
				{
					context.InterruptSkillCallback = (int entityId, int interruptedSkillId) =>
					{
						if (entityId == ((ObjectBase)context.OwnerEntity).Id)
						{
							OnSkillInterrupt(meshComp, context, interruptedSkillId);
						}
					};
					EventSystem.Instance.AddWithTarget(val, EEventName.CharInterruptSkill, context.InterruptSkillCallback);
				}
				else
				{
					Log instance7 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer7 = default;
					buffer7[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
					buffer7[1] = ("Animation", text);
					instance7.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] 未找到动画来源技能，仅在NotifyEnd解绑，无法提前处理技能打断", (ReadOnlySpan<(string, object)>)buffer7);
				}
				if (FollowOwnerActive)
				{
					context.OwnerActiveChangedCallback = (bool enable) =>
					{
						if (!enable)
						{
							OnOwnerDisable(meshComp, context);
						}
					};
					EventSystem.Instance.AddWithTarget(val, EEventName.AnimCompActiveStateChange, context.OwnerActiveChangedCallback);
				}
				if (!IsSmoothTransition || (!UseCurveMode && (double)context.EffectiveBlendTime <= 0.0001))
				{
					AttachToSlotImmediately(meshComp, context, actorWasVisible);
				}
				else
				{
					if (UseCurveMode)
					{
						UCurveFloat? moveCurve2 = MoveCurve;
						if (moveCurve2 == null || !((UnrealObject)moveCurve2).IsValid())
						{
							Log instance8 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer8 = default;
							buffer8[0] = ("ConcomitantEntityId", ((ObjectBase)worldEntity).Id);
							buffer8[1] = ("SummonCfgId", SummonCfgId);
							instance8.Error((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] 曲线模式未配置有效移动曲线，按瞬间贴合处理", (ReadOnlySpan<(string, object)>)buffer8);
							AttachToSlotImmediately(meshComp, context, actorWasVisible);
							goto IL_09a0;
						}
					}
					if (UseCurveMode && (double)context.EffectiveCurveDuration <= 0.0001)
					{
						Log instance9 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer9 = default;
						buffer9[0] = ("ConcomitantEntityId", ((ObjectBase)worldEntity).Id);
						buffer9[1] = ("SummonCfgId", SummonCfgId);
						buffer9[2] = ("CurveDuration", context.CurveDuration);
						buffer9[3] = ("TotalDuration", totalDuration);
						instance9.Error((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] 移动曲线时长无效，按瞬间贴合处理", (ReadOnlySpan<(string, object)>)buffer9);
						AttachToSlotImmediately(meshComp, context, actorWasVisible);
					}
				}
				goto IL_09a0;
			}
		}
		Log instance10 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer10 = default;
		buffer10[0] = ("OwnerEntityId", ((ObjectBase)val).Id);
		buffer10[1] = ("SummonCfgId", SummonCfgId);
		instance10.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Begin失败，未找到有效伴生物Actor", (ReadOnlySpan<(string, object)>)buffer10);
		return false;
		IL_09a0:
		Log instance11 = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer11 = default;
		buffer11[0] = ("Notify", ((UnrealUObject)this).GetName());
		buffer11[1] = ("OwnerEntityId", ((ObjectBase)val).Id);
		buffer11[2] = ("ConcomitantEntityId", ((ObjectBase)worldEntity).Id);
		buffer11[3] = ("SummonCfgId", SummonCfgId);
		buffer11[4] = ("Animation", text);
		buffer11[5] = ("SourceSkillId", valueOrDefault);
		buffer11[6] = ("SocketName", ((object)SwitchToSlotName/*cast due to constrained. prefix*/).ToString());
		buffer11[7] = ("State", context.Attached ? "已贴合" : "平滑过渡中");
		instance11.Info((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] ANS Begin成功", (ReadOnlySpan<(string, object)>)buffer11);
		return true;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSwitchConcomitantToSlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		if (!ContextMap.TryGetValue(meshComp, out SwitchConcomitantToSlotContext value))
		{
			return true;
		}
		if (value.State == EContextState.Interrupted)
		{
			if (((ObjectBase)value.OwnerEntity).Valid && value.OwnerEntity.Active)
			{
				ReleaseContext(meshComp, value, "SkillInterruptConfirmed");
			}
			return true;
		}
		if (value.State == EContextState.OwnerDisabled)
		{
			if (!((ObjectBase)value.OwnerEntity).Valid)
			{
				ReleaseContext(meshComp, value, "OwnerInvalid");
				return true;
			}
			if (value.OwnerEntity.Active)
			{
				float totalDuration = value.TotalDuration;
				ReleaseContext(meshComp, value, "OwnerRestore");
				return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
			}
			return true;
		}
		if (((ObjectBase)value.Entity).Valid && ((EntityComponent)value.ActorComp).Valid)
		{
			TsBaseCharacter actor = value.ActorComp.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				if (value.Attached)
				{
					USceneComponent rootComponent = ((AActor)value.ActorComp.Actor).RootComponent;
					if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
					{
						FTransform relativeTransform = rootComponent.GetRelativeTransform();
						if (!UKismetMathLibrary.NearlyEqual_TransformTransform(ref relativeTransform, ref value.AttachedRelativeTransform, 0.0001f, 0.0001f, 0.0001f))
						{
							((AActor)value.ActorComp.Actor).K2_SetActorRelativeTransform(ref value.AttachedRelativeTransform, false, ref WorldGlobal.SweepHitResult, true);
						}
					}
					return true;
				}
				value.ElapsedTime += frameDeltaTime;
				float num = (UseCurveMode ? MathUtils.Instance.RangeClamp(value.ElapsedTime / value.EffectiveCurveDuration, 0f, 1f, value.CurveMinTime, value.CurveMinTime + value.CurveDuration) : 0f);
				float val = (UseCurveMode ? MoveCurve.GetFloatValue(num) : (value.ElapsedTime / value.EffectiveBlendTime));
				float num2 = Math.Max(0f, Math.Min(val, 1f));
				FTransformDouble drivenTargetWorldTransform = GetDrivenTargetWorldTransform(meshComp, value);
				FTransformDouble value2 = UKismetMathLibrary.D_TLerp(ref value.StartWorldTransform, ref drivenTargetWorldTransform, num2, (ELerpInterpolationMode)0);
				value.ActorComp.SetActorTransform(value2, "TsAnimNotifyStateSwitchConcomitantToSlot.K2_NotifyTick", sweep: false);
				if ((double)num2 >= 0.9999)
				{
					AttachToSlot(meshComp, value);
				}
				return true;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ConcomitantEntityId", ((ObjectBase)value.Entity).Id);
		buffer[1] = ("SummonCfgId", SummonCfgId);
		buffer[2] = ("Animation", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
		instance.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] Tick中伴生物失效，停止驱动", (ReadOnlySpan<(string, object)>)buffer);
		ReleaseContext(meshComp, value, "TickInvalid");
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSwitchConcomitantToSlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (!ContextMap.TryGetValue(meshComp, out SwitchConcomitantToSlotContext value))
		{
			return true;
		}
		if (value.AnimationName != (((animation != null) ? ((UnrealUObject)animation).GetName() : null) ?? string.Empty))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Notify", ((UnrealUObject)this).GetName());
			buffer[1] = ("ContextAnimation", value.AnimationName);
			buffer[2] = ("Animation", (animation != null) ? ((UnrealUObject)animation).GetName() : null);
			instance.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] NotifyEnd动画与活动上下文不匹配，跳过清理", (ReadOnlySpan<(string, object)>)buffer);
			return true;
		}
		ReleaseContext(meshComp, value, "NotifyEnd");
		return true;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSwitchConcomitantToSlot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "切换伴生物到指定插槽";
	}

	private void OnSkillInterrupt(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context, int interruptedSkillId)
	{
		if (interruptedSkillId == context.SourceSkillId)
		{
			if (FollowOwnerActive)
			{
				context.State = EContextState.Interrupted;
				DetachAndRestore(context, "SkillInterrupt");
			}
			else
			{
				ReleaseContext(meshComp, context, "SkillInterrupt");
			}
		}
	}

	private void OnOwnerDisable(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context)
	{
		if (!ContextMap.TryGetValue(meshComp, out SwitchConcomitantToSlotContext value) || value != context)
		{
			return;
		}
		bool flag = context.State == EContextState.Driving;
		Entity ownerEntity = context.OwnerEntity;
		Entity entity = context.Entity;
		bool sync = ((ObjectBase)ownerEntity).Valid && (ownerEntity.GetComponent<BaseActorComponent>()?.IsAutonomousProxy ?? false);
		if (flag)
		{
			context.State = EContextState.OwnerDisabled;
			if (context.OwnerActiveChangedCallback != null)
			{
				EventSystem.Instance.RemoveWithTarget(ownerEntity, EEventName.AnimCompActiveStateChange, context.OwnerActiveChangedCallback);
				context.OwnerActiveChangedCallback = null;
			}
			DetachAndRestore(context, "OwnerDisable");
		}
		else
		{
			ReleaseContext(meshComp, context, "OwnerDisableAfterInterrupt");
		}
		if (((ObjectBase)entity).Valid)
		{
			CreatureController.Instance.SetEntityEnable(entity, enable: false, "TsAnimNotifyStateSwitchConcomitantToSlot.OwnerDisable", sync);
		}
	}

	private FTransformDouble GetDrivenTargetWorldTransform(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = ((USceneComponent)meshComp).D_GetSocketTransform(SwitchToSlotName, (ERelativeTransformSpace)0);
		FTransformDouble result = UKismetMathLibrary.D_ComposeTransforms(ref context.SlotTransform, ref val);
		if (FollowSlotRotation)
		{
			return result;
		}
		return new FTransformDouble(ref context.StartWorldTransform.Rotation, ref result.Translation, ref result.Scale3D);
	}

	private void AttachToSlotImmediately(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context, bool actorWasVisible)
	{
		if (ShouldHideInstantAttach(meshComp, context, actorWasVisible))
		{
			SummonedSkillUtil.BeginSlotAttachTransition(context.Entity, context.ActorComp);
		}
		AttachToSlot(meshComp, context);
	}

	private bool ShouldHideInstantAttach(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context, bool actorWasVisible)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!actorWasVisible)
		{
			return false;
		}
		USceneComponent rootComponent = ((AActor)context.ActorComp.Actor).RootComponent;
		if ((object)((rootComponent != null) ? rootComponent.GetAttachParent() : null) == meshComp)
		{
			FName attachSocketName = rootComponent.GetAttachSocketName();
			if (attachSocketName.Equals(SwitchToSlotName))
			{
				return false;
			}
		}
		FTransformDouble drivenTargetWorldTransform = GetDrivenTargetWorldTransform(meshComp, context);
		return FVectorDouble.DistSquared(ref context.StartWorldTransform.Translation, ref drivenTargetWorldTransform.Translation) > 10000.0;
	}

	private void AttachToSlot(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (context.Attached)
		{
			return;
		}
		TsBaseCharacter actor = context.ActorComp.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		TsBaseCharacter actor2 = context.ActorComp.Actor;
		((AActor)actor2).K2_AttachToComponent((USceneComponent)(object)meshComp, SwitchToSlotName, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
		((AActor)actor2).D_K2_SetActorRelativeTransform(ref context.SlotTransform, false, ref WorldGlobal.SweepHitResult, true);
		if (!FollowSlotRotation)
		{
			USceneComponent rootComponent = ((AActor)actor2).RootComponent;
			if (rootComponent != null)
			{
				rootComponent.SetAbsolute(false, true, false);
			}
			context.ActorComp.SetActorTransform(GetDrivenTargetWorldTransform(meshComp, context), "TsAnimNotifyStateSwitchConcomitantToSlot.AttachToSlot", sweep: false);
		}
		context.AttachedRelativeTransform = ((AActor)actor2).RootComponent.GetRelativeTransform();
		context.Attached = true;
	}

	private void ReleaseContext(USkeletalMeshComponent meshComp, SwitchConcomitantToSlotContext context, string reason)
	{
		if (ContextMap.TryGetValue(meshComp, out SwitchConcomitantToSlotContext value) && value == context)
		{
			ContextMap.Remove(meshComp);
			if (context.OwnerActiveChangedCallback != null)
			{
				EventSystem.Instance.RemoveWithTarget(context.OwnerEntity, EEventName.AnimCompActiveStateChange, context.OwnerActiveChangedCallback);
				context.OwnerActiveChangedCallback = null;
			}
			DetachAndRestore(context, reason);
		}
	}

	private void DetachAndRestore(SwitchConcomitantToSlotContext context, string reason)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (context.InterruptSkillCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(context.OwnerEntity, EEventName.CharInterruptSkill, context.InterruptSkillCallback);
			context.InterruptSkillCallback = null;
		}
		if (!context.Attached && !context.MovementTickDisableHandle.HasValue && !context.CollisionDisableHandle.HasValue)
		{
			return;
		}
		TsBaseCharacter actor = context.ActorComp.Actor;
		if (((ObjectBase)context.Entity).Valid && ((EntityComponent)context.ActorComp).Valid && actor != null && ((UnrealObject)actor).IsValid())
		{
			if (context.Attached)
			{
				FTransformDouble value = ((AActor)actor).D_GetTransform();
				((AActor)actor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				USceneComponent rootComponent = ((AActor)actor).RootComponent;
				if (rootComponent != null)
				{
					rootComponent.SetAbsolute(context.OriginalAbsoluteLocation, context.OriginalAbsoluteRotation, context.OriginalAbsoluteScale);
				}
				context.ActorComp.SetActorTransform(value, "TsAnimNotifyStateSwitchConcomitantToSlot.ReleaseContext", sweep: false);
			}
			context.Attached = false;
			if (context.MovementTickDisableHandle.HasValue)
			{
				UeMovementTickManageComponent component = context.Entity.GetComponent<UeMovementTickManageComponent>();
				if (component != null)
				{
					((EntityComponent)component).Enable(context.MovementTickDisableHandle, "TsAnimNotifyStateSwitchConcomitantToSlot");
				}
				context.MovementTickDisableHandle = null;
			}
			if (context.CollisionDisableHandle.HasValue)
			{
				context.ActorComp.EnableCollision(context.CollisionDisableHandle.Value);
				context.CollisionDisableHandle = null;
			}
			if (!context.OriginalCollisionEnabled && ((AActor)actor).GetActorEnableCollision())
			{
				((AActor)actor).SetActorEnableCollision(false);
			}
		}
		else
		{
			context.Attached = false;
			context.MovementTickDisableHandle = null;
			context.CollisionDisableHandle = null;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("ConcomitantEntityId", ((ObjectBase)context.Entity).Id);
			buffer[2] = ("SummonCfgId", SummonCfgId);
			instance.Warn((ELogModule)35, (ELogAuthor)115, "[SwitchConcomitantToSlot] End清理时伴生物已失效", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSwitchConcomitantToSlot.TsAnimNotifyStateSwitchConcomitantToSlot_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateSwitchConcomitantToSlot()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateSwitchConcomitantToSlot(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateSwitchConcomitantToSlot(nint NativeObjectPtr)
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
