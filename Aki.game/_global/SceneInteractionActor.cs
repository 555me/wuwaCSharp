using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Fight.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using AkiClient.Game.Aki.Render.RuntimeBP.StateMachineEffect;
using AkiClient.Game.Aki.Scene.Assets.Levels.LiNaXiTa.QiQiu.ZhuCheng.SkinMesh.SK_Sev_Mon_01AL.CommonAnim.Montage;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.MechanismTimeline;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionActor.SceneInteractionActor_C")]
public class SceneInteractionActor : AKuroSceneInteractionActor, IUnrealUObject, IUnrealObject
{
	private sealed class PendingState(EKuroSceneInteractionState targetState, bool needTransition, bool jumpToEnd)
	{
		public readonly EKuroSceneInteractionState TargetState = targetState;

		public readonly bool NeedTransition = needTransition;

		public readonly bool JumpToEnd = jumpToEnd;
	}

	internal sealed class DestructibleDelegateOwnerRegistry : IStaticVariableResetter
	{
		private static WeakMap<AKuroDestructibleActor, SceneInteractionActor>? Owners;

		static DestructibleDelegateOwnerRegistry()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}

		public static void SetOwner(AKuroDestructibleActor destructibleActor, SceneInteractionActor owner)
		{
			if (Owners == null)
			{
				Owners = new WeakMap<AKuroDestructibleActor, SceneInteractionActor>();
			}
			Owners.Set(destructibleActor, owner);
		}

		public static bool TryReleaseOwner(AKuroDestructibleActor destructibleActor, SceneInteractionActor expectedOwner)
		{
			SceneInteractionActor sceneInteractionActor = default;
			if (Owners == null || !Owners.TryGetValue(destructibleActor, ref sceneInteractionActor) || sceneInteractionActor != expectedOwner)
			{
				return false;
			}
			Owners.Remove(destructibleActor);
			return true;
		}

		public static void CreateStaticDefaultValue()
		{
			Owners?.Clear();
			Owners = new WeakMap<AKuroDestructibleActor, SceneInteractionActor>();
		}

		public static void ResetStaticDefaultValue()
		{
			Owners?.Clear();
			Owners = null;
		}
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetOverrideSeqBindActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actorToBind;

		[FieldOffset(8)]
		public FString bindingName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UnsetOverrideSeqBindActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actorToUnbind;

		[FieldOffset(8)]
		public FString bindingName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CheckAllEffectPlaying_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PlayKuroSkeletalMeshDestruction_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public bool isJumpToEnd;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OverrideKuroDestructibleActorPhysicsVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public nint skeletalMeshDestruction;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetActiveSequenceRemainTime_FunctionParams
	{
		[FieldOffset(0)]
		public nint sequence;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ApplyAnimOptimizationParams_FunctionParams
	{
		[FieldOffset(0)]
		public bool bUseDistanceMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PostAutoMergeEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString eventName;

		[FieldOffset(16)]
		public float tagId;

		[FieldOffset(20)]
		public bool follow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PostTagEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString eventName;

		[FieldOffset(16)]
		public FGameplayTag tag;

		[FieldOffset(28)]
		public bool follow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __StopTagAkEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __UpdateProjectionActorTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddMatrialDataForChildrenActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint materialData;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __ResetTagActorHide_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDirectorBySequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint sequence;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __StopExtraEffectOnTagsChange_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	private const float DEFAULT_DAMAGE_AMOUNT = 1f;

	private string LevelName = string.Empty;

	private int HandleId;

	private int EntityId;

	public int PbDataId;

	private Action? OnInitCallback;

	public bool Active = true;

	private ULevelSequencePlayer? ActiveSequencePlayer;

	private Dictionary<ULevelSequence, ALevelSequenceActor>? ActiveSequenceDirectorMap;

	private Dictionary<ALevelSequenceActor, SequenceDirectorConfig>? DirectorConfigMap;

	private Dictionary<int, EffectInfo>? ActiveEffectInfoMap;

	private Nullable CurrentStateKey;

	private SSceneInteractionitem? CurrentState;

	private readonly LinkedList<PendingState> PendingStates = new LinkedList<PendingState>();

	private PendingState? NextState;

	private bool InDoSwitchState;

	private bool InTransition;

	private bool InWaitingForPlayableFinished;

	private bool TransitionStateJumpToEnd;

	private bool IsUseTransitionTime;

	private float SwitchingStateRemainTime;

	private bool IsPlayBack;

	private UKuroSceneInteractionActorSystem? KuroSceneInteractionActorSystem;

	private AActor? ProjectionRootActor;

	private bool IsProjecting;

	public CharRenderingComponent? CharRenderingComponent;

	public int CharRenderingKey;

	public Nullable HitLocation;

	public FVectorDouble HitDirection = new FVectorDouble(0.0, 0.0, 1.0);

	public Nullable RangeOtherActorLocation;

	public Vector? RangeOtherActorVelocityProxy;

	public Dictionary<CharRenderingComponent, int>? CharRenderingComponents;

	public HashSet<BP_EffectActor_C>? CrossStateEffectActors;

	public Dictionary<AActor, FTransformDouble>? ActorsOriginalRelTransform;

	private BP_BasePlatform_C? BasePlatformInternal;

	private Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>? RevertMaterialComponentsMaps;

	private float CurrentStateAkEventHandle;

	private bool MergeCurrentStateAkEvent;

	private Dictionary<FGameplayTag, int>? PlayingTagAkEventHandle;

	private BP_GlobalGI_C? GlobalGi;

	private Dictionary<ASkeletalMeshActor, SkeletalMontageConfig>? SkeletalMontageConfigMap;

	private int SkeletalMeshDestructibleActorInitCount;

	private HashSet<AKuroDestructibleActor>? SkeletalMeshDestructibleActorsInternal;

	private HashSet<AKuroDestructibleActor>? BoundDestructibleActors;

	private int DebugTickId = -1;

	private List<BP_EffectActor_C> PendingStateEffects = new List<BP_EffectActor_C>();

	private int PendingStateEffectTickId = -1;

	private readonly Dictionary<FGameplayTag, List<BP_EffectActor_C>> PendingTagEffects = new Dictionary<FGameplayTag, List<BP_EffectActor_C>>();

	private int PendingTagEffectTickId = -1;

	private readonly Dictionary<BP_EffectActor_C, int> PendingCrossStateEffects = new Dictionary<BP_EffectActor_C, int>();

	private int PendingCrossStateEffectTickId = -1;

	public Dictionary<int, int> AkEventPostHandle = new Dictionary<int, int>();

	private Dictionary<string, AActor>? OverrideSeqBindActors;

	private bool IsAbpAnimPlayEnd;

	private List<int>? TagCharDaHandleList;

	private readonly Dictionary<(string ReferenceActorKey, FName ParameterName), SceneInteractionEffectParameterBinding> ActorEffectParameterBindings = new Dictionary<(string, FName), SceneInteractionEffectParameterBinding>();

	private readonly Dictionary<(string ReferenceActorKey, FName ParameterName), SceneInteractionMeshParameterBinding> ActorMeshParameterBindings = new Dictionary<(string, FName), SceneInteractionMeshParameterBinding>();

	private Action<int>? OnEffectFinishCallback;

	private Action<ELoadEffectResult, int, bool>? OnEffectPlayingCallback;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionActor.SceneInteractionActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaxPendingStateCount;

	private static int __PropertyOffset_States;

	private TMap<EKuroSceneInteractionState, SSceneInteractionitem?>? _States;

	private static int __PropertyOffset_Effects;

	private TMap<ESceneInteractionEffect, SScenePropertyEffect?>? _Effects;

	private static int __PropertyOffset_EffectsInheritTimeDilation;

	private TArray<BP_EffectActor_C>? _EffectsInheritTimeDilation;

	private static int __PropertyOffset_EndEffects;

	private TMap<ESceneInteractionEffect, BP_EffectActor_C?>? _EndEffects;

	private static int __PropertyOffset_ReferenceActors;

	private TMap<string, AActor>? _ReferenceActors;

	private static int __PropertyOffset_TagsAndCorrespondingEffects;

	private TMap<FGameplayTag, SSceneInteractionTags>? _TagsAndCorrespondingEffects;

	private static int __PropertyOffset_CollisionActors;

	private TArray<AActor>? _CollisionActors;

	private static int __PropertyOffset_PartCollisionActorsAndCorrespondingTags;

	private TMap<AActor, FGameplayTag>? _PartCollisionActorsAndCorrespondingTags;

	private static int __PropertyOffset_InteractionEffectHookActors;

	private TArray<AActor>? _InteractionEffectHookActors;

	private static int __PropertyOffset_CharacterForOrgan;

	private static int __PropertyOffset_ActorsForProjection;

	private TArray<AActor>? _ActorsForProjection;

	private static int __PropertyOffset_MaterialForProjection;

	private static int __PropertyOffset_ReceivingDecalsActors;

	private TArray<AActor>? _ReceivingDecalsActors;

	private static int __PropertyOffset_StaticMeshList;

	private TArray<UStaticMesh>? _StaticMeshList;

	private static int __PropertyOffset_RangeOtherActorVelocitySource;

	private static int __PropertyOffset_SkeletalMeshActors;

	private TArray<ASkeletalMeshActor>? _SkeletalMeshActors;

	private static int __PropertyOffset_AllSkeletalMeshActors;

	private TArray<ASkeletalMeshActor>? _AllSkeletalMeshActors;

	private static int __PropertyOffset_InteractionMaterialController;

	private static int __PropertyOffset_OverrideEffectActor;

	private static int __PropertyOffset_需要过渡状态;

	private static int __PropertyOffset_跳过表现过程;

	private static int __PropertyOffset_模拟状态;

	private static int __PropertyOffset_模拟Tag;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MaxPendingStateCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPendingStateCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPendingStateCount) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<EKuroSceneInteractionState, SSceneInteractionitem?> States
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _States ?? (_States = new TMap<EKuroSceneInteractionState, SSceneInteractionitem>(((UnrealObject)this).NativePtr + __PropertyOffset_States, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<ESceneInteractionEffect, SScenePropertyEffect?> Effects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Effects ?? (_Effects = new TMap<ESceneInteractionEffect, SScenePropertyEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_Effects, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<BP_EffectActor_C> EffectsInheritTimeDilation
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectsInheritTimeDilation ?? (_EffectsInheritTimeDilation = new TArray<BP_EffectActor_C>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectsInheritTimeDilation, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<ESceneInteractionEffect, BP_EffectActor_C?> EndEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EndEffects ?? (_EndEffects = new TMap<ESceneInteractionEffect, BP_EffectActor_C>(((UnrealObject)this).NativePtr + __PropertyOffset_EndEffects, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, AActor> ReferenceActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ReferenceActors ?? (_ReferenceActors = new TMap<string, AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ReferenceActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FGameplayTag, SSceneInteractionTags> TagsAndCorrespondingEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagsAndCorrespondingEffects ?? (_TagsAndCorrespondingEffects = new TMap<FGameplayTag, SSceneInteractionTags>(((UnrealObject)this).NativePtr + __PropertyOffset_TagsAndCorrespondingEffects, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<AActor> CollisionActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CollisionActors ?? (_CollisionActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<AActor, FGameplayTag> PartCollisionActorsAndCorrespondingTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PartCollisionActorsAndCorrespondingTags ?? (_PartCollisionActorsAndCorrespondingTags = new TMap<AActor, FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_PartCollisionActorsAndCorrespondingTags, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<AActor> InteractionEffectHookActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InteractionEffectHookActors ?? (_InteractionEffectHookActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionEffectHookActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TsBaseCharacter? CharacterForOrgan
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterForOrgan));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterForOrgan), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<AActor> ActorsForProjection
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActorsForProjection ?? (_ActorsForProjection = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ActorsForProjection, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UMaterialInstance? MaterialForProjection
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialForProjection));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialForProjection), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<AActor> ReceivingDecalsActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ReceivingDecalsActors ?? (_ReceivingDecalsActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ReceivingDecalsActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<UStaticMesh> StaticMeshList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StaticMeshList ?? (_StaticMeshList = new TArray<UStaticMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMeshList, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe BPELevelPrefabDestructibleOverlapSource RangeOtherActorVelocitySource
	{
		get
		{
			return *(BPELevelPrefabDestructibleOverlapSource*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeOtherActorVelocitySource);
		}
		set
		{
			*(BPELevelPrefabDestructibleOverlapSource*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeOtherActorVelocitySource) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<ASkeletalMeshActor> SkeletalMeshActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkeletalMeshActors ?? (_SkeletalMeshActors = new TArray<ASkeletalMeshActor>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<ASkeletalMeshActor> AllSkeletalMeshActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AllSkeletalMeshActors ?? (_AllSkeletalMeshActors = new TArray<ASkeletalMeshActor>(((UnrealObject)this).NativePtr + __PropertyOffset_AllSkeletalMeshActors, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe BP_InteractionMaterialController_C? InteractionMaterialController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_InteractionMaterialController_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionMaterialController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionMaterialController), (IUnrealUObject)(object)value);
		}
	}

	private HashSet<AKuroDestructibleActor> SkeletalMeshDestructibleActors
	{
		get
		{
			if (SkeletalMeshDestructibleActorsInternal == null)
			{
				SkeletalMeshDestructibleActorsInternal = new HashSet<AKuroDestructibleActor>();
			}
			return SkeletalMeshDestructibleActorsInternal;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? OverrideEffectActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideEffectActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideEffectActor), (IUnrealUObject)(object)value);
		}
	}

	public BP_BasePlatform_C? BasePlatform
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			if (BasePlatformInternal == null)
			{
				AActor attachParentActor = ((AActor)this).GetAttachParentActor();
				if (attachParentActor == null)
				{
					return null;
				}
				BasePlatformInternal = ActorSystem.Instance.Get(BP_BasePlatform_C.StaticClass(), ((AActor)this).D_GetTransform(), attachParentActor, true) as BP_BasePlatform_C;
				AttachToActorController.Instance.AttachToActor((AActor?)(object)BasePlatformInternal, attachParentActor, EDetachType.EntityDestroy, "SceneInteractionActor.BasePlatform", null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				AActor val = null;
				if (CollisionActors.Num() > 0)
				{
					val = CollisionActors.Get(0);
				}
				if (val == null)
				{
					val = attachParentActor;
				}
				FVector val2 = new FVector();
				FVectorDouble val3 = new FVectorDouble();
				val.D_GetActorBounds(true, ref val3, ref val2, true);
				FVector val4 = val2;
				float num = Math.Max(val4.X, Math.Max(val4.Y, val4.Z));
				num += 50f;
				BasePlatformInternal.LeaveSphereRadius = num;
				BasePlatformInternal.LeaveSphereCenter = new FVector(0f, 0f, 0f);
			}
			return BasePlatformInternal;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 需要过渡状态
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_需要过渡状态);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_需要过渡状态) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 跳过表现过程
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳过表现过程);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳过表现过程) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EKuroSceneInteractionState 模拟状态
	{
		get
		{
			return (EKuroSceneInteractionState)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_模拟状态));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_模拟状态) = (sbyte)(int)value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag 模拟Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_模拟Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_模拟Tag), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetOverrideSeqBindActor(AActor actorToBind, string? bindingName = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetOverrideSeqBindActor"), StaticClass(), ref num, ref num2))
		{
			SetOverrideSeqBindActor_Implementation(actorToBind, bindingName);
			return;
		}
		__SetOverrideSeqBindActor_FunctionParams* ptr = (__SetOverrideSeqBindActor_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->actorToBind = ((actorToBind != null) ? ((UnrealObject)actorToBind).NativePtr : 0);
		FString.CopyFrom((void*)(&ptr->bindingName), bindingName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetOverrideSeqBindActor_Implementation(AActor actorToBind, string? bindingName = null)
	{
		if (OverrideSeqBindActors == null)
		{
			OverrideSeqBindActors = new Dictionary<string, AActor>();
		}
		if (actorToBind == null || !((UnrealObject)actorToBind).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("LevelName", LevelName);
			buffer[2] = ("BindingName", bindingName);
			instance.Error((ELogModule)133, (ELogAuthor)40, "[SetOverrideSeqBindActor] 传入的Actor无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			string key = bindingName ?? UKismetSystemLibrary.GetDisplayName((UObject)(object)actorToBind);
			string.IsNullOrEmpty(bindingName);
			if (!OverrideSeqBindActors.ContainsKey(key) || OverrideSeqBindActors[key] != actorToBind)
			{
				OverrideSeqBindActors[key] = actorToBind;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void UnsetOverrideSeqBindActor(AActor actorToUnbind, string? bindingName = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("UnsetOverrideSeqBindActor"), StaticClass(), ref num, ref num2))
		{
			UnsetOverrideSeqBindActor_Implementation(actorToUnbind, bindingName);
			return;
		}
		__UnsetOverrideSeqBindActor_FunctionParams* ptr = (__UnsetOverrideSeqBindActor_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->actorToUnbind = ((actorToUnbind != null) ? ((UnrealObject)actorToUnbind).NativePtr : 0);
		FString.CopyFrom((void*)(&ptr->bindingName), bindingName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void UnsetOverrideSeqBindActor_Implementation(AActor actorToUnbind, string? bindingName = null)
	{
		if (OverrideSeqBindActors != null)
		{
			string key = bindingName ?? UKismetSystemLibrary.GetDisplayName((UObject)(object)actorToUnbind);
			string.IsNullOrEmpty(bindingName);
			if (OverrideSeqBindActors.ContainsKey(key) && OverrideSeqBindActors[key] == actorToUnbind)
			{
				OverrideSeqBindActors.Remove(key);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		PlayingTagAkEventHandle = new Dictionary<FGameplayTag, int>();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(EndPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)EndPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		ClearActorEffectParameterBindings();
		ClearActorMeshParameterBindings();
		UnbindDestructibleDelegates();
		if (BasePlatformInternal != null)
		{
			ActorSystem.Instance.Put("SceneInteractionActor.ReceiveEndPlay1", (AActor)(object)BasePlatformInternal, (TClearFunction)null);
		}
		if (GlobalGi != null)
		{
			ActorSystem.Instance.Put("SceneInteractionActor.ReceiveEndPlay2", (AActor)(object)GlobalGi, (TClearFunction)null);
		}
		StopCurrentStateAkEvent("清除状态及tag相关音效");
		if (PlayingTagAkEventHandle != null && PlayingTagAkEventHandle.Count > 0)
		{
			foreach (int value in PlayingTagAkEventHandle.Values)
			{
				AudioSystem.Instance.ExecuteAction(value, (EAudioActionType)0, (Nullable)null);
			}
			PlayingTagAkEventHandle.Clear();
		}
		RemoveDebugTicker();
		RemovePendingStateEffectTick();
		RemovePendingCrossStateEffectTick();
		RemovePendingTagEffectTick();
	}

	private void RemoveDebugTicker()
	{
		if (DebugTickId != -1)
		{
			TickSystem.Instance.Remove(DebugTickId);
			DebugTickId = -1;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddNewState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddNewState"), StaticClass(), ref num, ref num2))
		{
			AddNewState_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void AddNewState_Implementation()
	{
		States.Add((EKuroSceneInteractionState)(byte)States.Num(), (SSceneInteractionitem)null);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddNewEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddNewEffect"), StaticClass(), ref num, ref num2))
		{
			AddNewEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void AddNewEffect_Implementation()
	{
		Effects.Add((ESceneInteractionEffect)Effects.Num(), (SScenePropertyEffect)null);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddNewEndEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddNewEndEffect"), StaticClass(), ref num, ref num2))
		{
			AddNewEndEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void AddNewEndEffect_Implementation()
	{
		EndEffects.Add((ESceneInteractionEffect)EndEffects.Num(), (BP_EffectActor_C)null);
	}

	public void ChangeDirection(bool bPlayBack)
	{
		if ((bPlayBack && !IsPlayBack) || (!bPlayBack && IsPlayBack))
		{
			if (ActiveSequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)ActiveSequencePlayer).ChangePlaybackDirection();
			}
			if (CurrentState.AnimMontage.Montage != null && CurrentState.AnimMontage.SkeletalMesh != null)
			{
				CurrentState.AnimMontage.SkeletalMesh.SkeletalMeshComponent.SetPlayRate(0f - CurrentState.AnimMontage.SkeletalMesh.SkeletalMeshComponent.GetPlayRate());
			}
			IsPlayBack = !IsPlayBack;
		}
	}

	public void PlayStateBpMaterialRuntimeParUpdate(SSceneInteractionitem state)
	{
		if (state.BP_MaterialRuntimeParUpdate != null)
		{
			state.BP_MaterialRuntimeParUpdate.IsPlay = true;
			state.BP_MaterialRuntimeParUpdate.Set_Initialize();
		}
	}

	public void PlayIndependentEffect(ESceneInteractionEffect effectKey)
	{
		SScenePropertyEffect valueOrDefault = Effects.GetValueOrDefault(effectKey);
		if ((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null)
		{
			return;
		}
		if (valueOrDefault.Effect != null)
		{
			PlayEffect(valueOrDefault.Effect, "[SceneInteractionActor.PlayIndependentEffect]");
		}
		if (!((UnrealScriptStructProxy)(object)valueOrDefault.Material != (UnrealScriptStructProxy)null))
		{
			return;
		}
		for (int i = 0; i < valueOrDefault.Material.Actors.Num(); i++)
		{
			if (valueOrDefault.Material.Actors.Get(i) != null && valueOrDefault.Material.Data != null)
			{
				valueOrDefault.Material.TailIndex = ItemMaterialManager.Instance.AddMaterialData(valueOrDefault.Material.Actors.Get(i), valueOrDefault.Material.Data);
			}
		}
		Effects[effectKey] = valueOrDefault;
	}

	public void EndIndependentEffect(ESceneInteractionEffect effectKey)
	{
		SScenePropertyEffect valueOrDefault = Effects.GetValueOrDefault(effectKey);
		if ((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null)
		{
			return;
		}
		if (valueOrDefault.Effect != null)
		{
			StopEffect(valueOrDefault.Effect, "[SceneInteractionActor.EndIndependentEffect]", immediately: false);
		}
		if (ItemMaterialManager.Instance.AllActorControllerInfoMap != null)
		{
			for (int i = 0; i < valueOrDefault.Material.Actors.Num(); i++)
			{
				int handle = (int)valueOrDefault.Material.TailIndex - i;
				ItemMaterialManager.Instance.DisableActorData(handle);
			}
		}
	}

	public void PlayIndependentEndEffect(ESceneInteractionEffect effectKey)
	{
		BP_EffectActor_C valueOrDefault = EndEffects.GetValueOrDefault(effectKey);
		if (valueOrDefault != null)
		{
			PlayEffect(valueOrDefault, "[SceneInteractionActor.PlayIndependentEndEffect]");
		}
	}

	public void Update(float deltaSeconds)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (deltaSeconds > 0f && SkeletalMontageConfigMap != null)
		{
			foreach (KeyValuePair<ASkeletalMeshActor, SkeletalMontageConfig> item in SkeletalMontageConfigMap)
			{
				ASkeletalMeshActor key = item.Key;
				SkeletalMontageConfig value = item.Value;
				if (value.IsPendingApplyProps())
				{
					value.PendingFrameCount--;
					if (value.PendingFrameCount <= 0 && key.SkeletalMeshComponent != null)
					{
						((USceneComponent)key.SkeletalMeshComponent).SetHiddenInGame(value.PendingCompHiddenInGame, false);
						((USkinnedMeshComponent)key.SkeletalMeshComponent).VisibilityBasedAnimTickOption = value.PendingCompVisibilityBasedAnimTickOption;
					}
				}
			}
		}
		if (InTransition || InWaitingForPlayableFinished)
		{
			if (!CheckPlaying(deltaSeconds, CurrentState))
			{
				DoSwitchState(bWaitForCurrentFinished: false);
			}
		}
		else if (NextState != null || PendingStates.First != null)
		{
			DoSwitchState(CurrentState?.WaitForPlayableFinished ?? false);
		}
	}

	public void SetTimeDilation(float customTimeDilation)
	{
		if (((AActor)this).CustomTimeDilation != customTimeDilation)
		{
			((AActor)this).CustomTimeDilation = customTimeDilation;
			UpdateTimeDilation();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void UpdateTimeDilation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("UpdateTimeDilation"), StaticClass(), ref num, ref num2))
		{
			UpdateTimeDilation_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void UpdateTimeDilation_Implementation()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)CurrentState == (UnrealScriptStructProxy)null)
		{
			return;
		}
		float customTimeDilation = ((AActor)this).CustomTimeDilation;
		SSceneInteractionMontage animMontage = CurrentState.AnimMontage;
		if (animMontage.SkeletalMesh != null)
		{
			USkeletalMeshComponent skeletalMeshComponent = animMontage.SkeletalMesh.SkeletalMeshComponent;
			if (skeletalMeshComponent.GetAnimationMode() == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)0))
			{
				UAnimInstance animInstance = skeletalMeshComponent.GetAnimInstance();
				if (animInstance != null)
				{
					if (animInstance is ABP_LevelPrefabDaiyu_C aBP_LevelPrefabDaiyu_C)
					{
						aBP_LevelPrefabDaiyu_C.SetPlayRate(((AActor)this).CustomTimeDilation);
					}
					else
					{
						skeletalMeshComponent.SetPlayRate(animMontage.PlayRate * customTimeDilation);
					}
				}
			}
			else
			{
				skeletalMeshComponent.SetPlayRate(animMontage.PlayRate * customTimeDilation);
			}
		}
		if (ActiveSequenceDirectorMap != null && DirectorConfigMap != null)
		{
			foreach (ALevelSequenceActor value2 in ActiveSequenceDirectorMap.Values)
			{
				ULevelSequencePlayer sequencePlayer = value2.SequencePlayer;
				if (DirectorConfigMap.TryGetValue(value2, out SequenceDirectorConfig value) && sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
				{
					((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(value.PlayRate * customTimeDilation);
				}
			}
		}
		if (ActiveEffectInfoMap == null || ActiveEffectInfoMap.Count <= 0)
		{
			return;
		}
		foreach (EffectInfo value3 in ActiveEffectInfoMap.Values)
		{
			if (value3.IsInheritTimeDilation && EffectSystem.Instance.IsValid(value3.EffectId))
			{
				EffectSystem.Instance.SetTimeScale(value3.EffectId, customTimeDilation);
			}
		}
	}

	public void Init(int pbDataId, int handleId, string levelName, Action? onInit, int entityId = 0)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		PbDataId = pbDataId;
		HandleId = handleId;
		EntityId = entityId;
		LevelName = levelName;
		OnInitCallback = onInit;
		CurrentStateKey = (EKuroSceneInteractionState)21;
		PendingStates.Clear();
		NextState = null;
		InTransition = false;
		InWaitingForPlayableFinished = false;
		IsUseTransitionTime = false;
		SwitchingStateRemainTime = 0f;
		CurrentState = null;
		IsPlayBack = false;
		Active = true;
		TsBaseCharacter? characterForOrgan = CharacterForOrgan;
		FTransformDouble val2;
		if (characterForOrgan != null && ((UnrealObject)characterForOrgan).IsValid())
		{
			TsBaseCharacter? characterForOrgan2 = CharacterForOrgan;
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass());
			val2 = ((AActor)this).D_GetTransform();
			CharRenderingComponent = ((AActor)characterForOrgan2).D_AddComponentByClass(val, false, ref val2, false, default(FName)) as CharRenderingComponent;
			CharRenderingComponent.Init(CharacterForOrgan.RenderType);
			CharRenderingKey = 0;
		}
		CharRenderingComponents = new Dictionary<CharRenderingComponent, int>();
		if (SkeletalMeshActors != null)
		{
			for (int i = 0; i < SkeletalMeshActors.Num(); i++)
			{
				ASkeletalMeshActor val3 = SkeletalMeshActors.Get(i);
				if (val3 != null)
				{
					CharRenderingComponent charRenderingComponent = ((AActor)val3).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
					CharRenderingComponents.Add(charRenderingComponent, i);
					charRenderingComponent.Init(ECharacterRenderingType.Monster);
					if (val3.SkeletalMeshComponent != null)
					{
						charRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)val3.SkeletalMeshComponent);
					}
				}
			}
		}
		OnEffectFinishCallback = (int handle) =>
		{
			ActiveEffectInfoMap?.Remove(handle);
		};
		OnEffectPlayingCallback = (ELoadEffectResult result, int handle, bool notifyAllEffectPlaying) =>
		{
			if (((UnrealObject)this).IsValid() && result == ELoadEffectResult.Success && EffectSystem.Instance.IsValid(handle) && ActiveEffectInfoMap != null && ActiveEffectInfoMap.TryGetValue(handle, out EffectInfo value) && ((UnrealObject)value.Effect).IsValid() && value.Effect.EffectComponent == handle)
			{
				value.IsPlaying = true;
				EventSystem.Instance.EmitWithTarget(this, EEventName.OnSceneInteractionEffectPlaybackReady, handle);
				if (notifyAllEffectPlaying && CheckAllEffectPlaying())
				{
					EventSystem.Instance.Emit(EEventName.OnSceneInteractionAllEffectPlaying, HandleId);
				}
			}
		};
		if (States != null)
		{
			for (int num = 0; num < States.Num(); num++)
			{
				if (!States.IsValidIndex(num))
				{
					continue;
				}
				EKuroSceneInteractionState key = States.GetKey(num);
				SSceneInteractionitem valueOrDefault = States.GetValueOrDefault(key);
				if ((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null || valueOrDefault.CrossStateEffects == null)
				{
					continue;
				}
				for (int num2 = 0; num2 < valueOrDefault.CrossStateEffects.Num(); num2++)
				{
					SSceneInteractionCrossStateEffect sSceneInteractionCrossStateEffect = valueOrDefault.CrossStateEffects.Get(num2);
					if (!((UnrealScriptStructProxy)(object)sSceneInteractionCrossStateEffect == (UnrealScriptStructProxy)null) && sSceneInteractionCrossStateEffect.Effect != null)
					{
						if (CrossStateEffectActors == null)
						{
							CrossStateEffectActors = new HashSet<BP_EffectActor_C>();
						}
						CrossStateEffectActors.Add(sSceneInteractionCrossStateEffect.Effect);
					}
				}
			}
		}
		if (ReferenceActors != null && ReferenceActors.Num() > 0)
		{
			ActorsOriginalRelTransform = new Dictionary<AActor, FTransformDouble>();
			for (int num3 = 0; num3 < ReferenceActors.Num(); num3++)
			{
				string key2 = ReferenceActors.GetKey(num3);
				AActor valueOrDefault2 = ReferenceActors.GetValueOrDefault(key2);
				if (valueOrDefault2 != null)
				{
					val2 = valueOrDefault2.D_GetTransform();
					FTransformDouble val4 = ((AActor)this).D_GetTransform();
					FTransformDouble relativeTransform = val2.GetRelativeTransform(ref val4);
					ActorsOriginalRelTransform[valueOrDefault2] = relativeTransform;
				}
			}
		}
		RevertMaterialComponentsMaps = new Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>();
		if (States != null)
		{
			int num4 = 0;
			for (int num5 = States.Num(); num4 < num5; num4++)
			{
				EKuroSceneInteractionState key3 = States.GetKey(num4);
				SSceneInteractionitem valueOrDefault3 = States.GetValueOrDefault(key3);
				foreach (TArray<AKuroDestructibleActor> item in new List<TArray<AKuroDestructibleActor>>
				{
					valueOrDefault3.SkeletalMeshDestructible.PlayDestructionAllImmediately,
					valueOrDefault3.SkeletalMeshDestructible.CanPlayDestructionWhenHit
				})
				{
					int num6 = 0;
					for (int num7 = item.Num(); num6 < num7; num6++)
					{
						AKuroDestructibleActor val5 = item.Get(num6);
						if (val5 != null && ((UnrealObject)val5).IsValid())
						{
							SkeletalMeshDestructibleActors.Add(val5);
						}
					}
				}
			}
		}
		if (TagsAndCorrespondingEffects != null)
		{
			int num8 = 0;
			for (int num9 = TagsAndCorrespondingEffects.Num(); num8 < num9; num8++)
			{
				FGameplayTag key4 = TagsAndCorrespondingEffects.GetKey(num8);
				SSceneInteractionTags valueOrDefault4 = TagsAndCorrespondingEffects.GetValueOrDefault(key4);
				int num10 = 0;
				for (int num11 = valueOrDefault4.SkeletalMeshDestructibleActors.Num(); num10 < num11; num10++)
				{
					AKuroDestructibleActor val6 = valueOrDefault4.SkeletalMeshDestructibleActors.Get(num10);
					if (val6 != null && ((UnrealObject)val6).IsValid())
					{
						SkeletalMeshDestructibleActors.Add(val6);
					}
				}
			}
		}
		UnbindDestructibleDelegates();
		HashSet<AKuroDestructibleActor> skeletalMeshDestructibleActorsInternal = SkeletalMeshDestructibleActorsInternal;
		if (skeletalMeshDestructibleActorsInternal != null && skeletalMeshDestructibleActorsInternal.Count > 0)
		{
			SkeletalMeshDestructibleActorInitCount = 0;
			foreach (AKuroDestructibleActor item2 in SkeletalMeshDestructibleActorsInternal)
			{
				if (item2 == null || !((UnrealObject)item2).IsValid())
				{
					SkeletalMeshDestructibleActorInitCount++;
					continue;
				}
				if (item2.IsTrunksInitialized())
				{
					SkeletalMeshDestructibleActorInitCount++;
					continue;
				}
				item2.TrunksInitializedDelegate.Bind((Action)OnTrunksInitialized);
				DestructibleDelegateOwnerRegistry.SetOwner(item2, this);
				if (BoundDestructibleActors == null)
				{
					BoundDestructibleActors = new HashSet<AKuroDestructibleActor>();
				}
				BoundDestructibleActors.Add(item2);
			}
			if (SkeletalMeshDestructibleActorInitCount >= SkeletalMeshDestructibleActorsInternal.Count)
			{
				OnInitCallback?.Invoke();
			}
		}
		else
		{
			OnInitCallback?.Invoke();
		}
		if (!LevelPrefabConfigModel.Instance.IsCloseUroPrefab(LevelName))
		{
			ApplyAnimOptimizationParams();
		}
	}

	private void UnbindDestructibleDelegates()
	{
		if (BoundDestructibleActors == null)
		{
			return;
		}
		foreach (AKuroDestructibleActor boundDestructibleActor in BoundDestructibleActors)
		{
			if (DestructibleDelegateOwnerRegistry.TryReleaseOwner(boundDestructibleActor, this) && ((UnrealObject)boundDestructibleActor).IsValid())
			{
				((FScriptDelegate)boundDestructibleActor.TrunksInitializedDelegate).Unbind();
			}
		}
		BoundDestructibleActors.Clear();
		BoundDestructibleActors = null;
	}

	public void Clear()
	{
		ClearActorEffectParameterBindings();
		ClearActorMeshParameterBindings();
		UnbindDestructibleDelegates();
		SkeletalMeshDestructibleActorsInternal = null;
		if (ActiveSequenceDirectorMap == null)
		{
			return;
		}
		foreach (ULevelSequence key in ActiveSequenceDirectorMap.Keys)
		{
			StopSequence(key);
		}
	}

	private void OnTrunksInitialized()
	{
		if (SkeletalMeshDestructibleActorsInternal != null)
		{
			SkeletalMeshDestructibleActorInitCount++;
			if (SkeletalMeshDestructibleActorInitCount >= SkeletalMeshDestructibleActorsInternal.Count)
			{
				UnbindDestructibleDelegates();
				OnInitCallback?.Invoke();
			}
		}
	}

	public AActor? GetActorByKey(string key)
	{
		if (ReferenceActors != null)
		{
			AActor result = default;
			if (!ReferenceActors.TryGetValue(key, ref result))
			{
				return null;
			}
			return result;
		}
		return null;
	}

	public TArray<AActor>? GetRefActorsByTag(FGameplayTag tag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects != null && TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			return sSceneInteractionTags?.Actors;
		}
		return null;
	}

	public TMap<string, AActor>? GetAllActor()
	{
		if (ReferenceActors != null)
		{
			return ReferenceActors;
		}
		return null;
	}

	public Nullable GetActorOriginalRelTransform(AActor actor)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (ActorsOriginalRelTransform == null || actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (ActorsOriginalRelTransform.TryGetValue(actor, out var value))
		{
			return value;
		}
		return null;
	}

	public bool BindEffectIntParameter(string referenceActorKey, string parameterName, int value)
	{
		return GetOrCreateEffectParameterBinding(referenceActorKey, parameterName)?.SetIntParameter(value) ?? false;
	}

	public bool BindEffectFloatParameter(string referenceActorKey, string parameterName, float value)
	{
		return GetOrCreateEffectParameterBinding(referenceActorKey, parameterName)?.SetFloatParameter(value) ?? false;
	}

	public bool BindEffectVectorParameter(string referenceActorKey, string parameterName, FVector value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return GetOrCreateEffectParameterBinding(referenceActorKey, parameterName)?.SetVectorParameter(value) ?? false;
	}

	public bool BindEffectColorParameter(string referenceActorKey, string parameterName, FLinearColor value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return GetOrCreateEffectParameterBinding(referenceActorKey, parameterName)?.SetColorParameter(value) ?? false;
	}

	public bool BindEffectObjectParameter(string referenceActorKey, string parameterName, UClassStackOnlyPtr declaredClass, UObject? value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!declaredClass.IsValid() || (value != null && (!((UnrealObject)value).IsValid() || !((UnrealUObject)value).IsA(declaredClass))))
		{
			return false;
		}
		return GetOrCreateEffectParameterBinding(referenceActorKey, parameterName)?.SetObjectParameter(declaredClass, value) ?? false;
	}

	public void UnbindEffectParameter(string referenceActorKey, string parameterName, bool clearAppliedParameter = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(referenceActorKey) && !string.IsNullOrEmpty(parameterName))
		{
			FName checkDynamicFName = FNameUtil.GetCheckDynamicFName(parameterName);
			if (ActorEffectParameterBindings.Remove((referenceActorKey, checkDynamicFName), out SceneInteractionEffectParameterBinding value))
			{
				value.ClearBinding(clearAppliedParameter);
			}
		}
	}

	private SceneInteractionEffectParameterBinding? GetOrCreateEffectParameterBinding(string referenceActorKey, string parameterName)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)this).IsValid() || string.IsNullOrEmpty(referenceActorKey) || string.IsNullOrEmpty(parameterName))
		{
			return null;
		}
		AActor actorByKey = GetActorByKey(referenceActorKey);
		if (actorByKey != null && ((UnrealObject)actorByKey).IsValid() && !(actorByKey is BP_EffectActor_C))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("ActorKey", referenceActorKey);
			buffer[2] = ("ParameterName", parameterName);
			instance.Warn((ELogModule)76, (ELogAuthor)40, "特效参数绑定目标不是特效Actor", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		FName checkDynamicFName = FNameUtil.GetCheckDynamicFName(parameterName);
		foreach (var (key, sceneInteractionEffectParameterBinding2) in ActorEffectParameterBindings)
		{
			if (key.Item2 == checkDynamicFName && key.Item1 != referenceActorKey && actorByKey != null && ((UnrealObject)actorByKey).IsValid() && GetActorByKey(key.Item1) == actorByKey)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", PbDataId);
				buffer2[1] = ("OldActorKey", key.Item1);
				buffer2[2] = ("NewActorKey", referenceActorKey);
				buffer2[3] = ("ParameterName", parameterName);
				instance2.Info((ELogModule)76, (ELogAuthor)40, "存在不同引用Key指向同一Actor，清理旧的特效参数绑定", (ReadOnlySpan<(string, object)>)buffer2);
				ActorEffectParameterBindings.Remove(key);
				sceneInteractionEffectParameterBinding2.ClearBinding();
			}
		}
		(string, FName) key2 = (referenceActorKey, checkDynamicFName);
		if (!ActorEffectParameterBindings.TryGetValue(key2, out SceneInteractionEffectParameterBinding value))
		{
			value = new SceneInteractionEffectParameterBinding(this, referenceActorKey, checkDynamicFName);
			ActorEffectParameterBindings[key2] = value;
			value.StartBinding();
		}
		return value;
	}

	private void ClearActorEffectParameterBindings()
	{
		foreach (SceneInteractionEffectParameterBinding value in ActorEffectParameterBindings.Values)
		{
			value.ClearBinding();
		}
		ActorEffectParameterBindings.Clear();
	}

	public bool BindMeshTextureParameter(string referenceActorKey, string parameterName, UTexture value)
	{
		if (!((UnrealObject)value).IsValid())
		{
			return false;
		}
		return GetOrCreateMeshParameterBinding(referenceActorKey, parameterName)?.SetTextureParameter(value) ?? false;
	}

	public bool BindMeshVectorParameter(string referenceActorKey, string parameterName, FLinearColor value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return GetOrCreateMeshParameterBinding(referenceActorKey, parameterName)?.SetVectorParameter(value) ?? false;
	}

	public void UnbindMeshParameter(string referenceActorKey, string parameterName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(referenceActorKey) && !string.IsNullOrEmpty(parameterName))
		{
			FName checkDynamicFName = FNameUtil.GetCheckDynamicFName(parameterName);
			if (ActorMeshParameterBindings.Remove((referenceActorKey, checkDynamicFName), out SceneInteractionMeshParameterBinding value))
			{
				value.ClearBinding();
			}
		}
	}

	private SceneInteractionMeshParameterBinding? GetOrCreateMeshParameterBinding(string referenceActorKey, string parameterName)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)this).IsValid() || string.IsNullOrEmpty(referenceActorKey) || string.IsNullOrEmpty(parameterName))
		{
			return null;
		}
		AActor actorByKey = GetActorByKey(referenceActorKey);
		if (actorByKey != null && ((UnrealObject)actorByKey).IsValid() && !(actorByKey is AStaticMeshActor))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("ActorKey", referenceActorKey);
			buffer[2] = ("ParameterName", parameterName);
			instance.Warn((ELogModule)76, (ELogAuthor)40, "mesh参数绑定目标不是StaticMeshActor", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		FName checkDynamicFName = FNameUtil.GetCheckDynamicFName(parameterName);
		foreach (var (key, sceneInteractionMeshParameterBinding2) in ActorMeshParameterBindings)
		{
			if (key.Item2 == checkDynamicFName && key.Item1 != referenceActorKey && actorByKey != null && ((UnrealObject)actorByKey).IsValid() && GetActorByKey(key.Item1) == actorByKey)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", PbDataId);
				buffer2[1] = ("OldActorKey", key.Item1);
				buffer2[2] = ("NewActorKey", referenceActorKey);
				buffer2[3] = ("ParameterName", parameterName);
				instance2.Info((ELogModule)76, (ELogAuthor)40, "存在不同引用Key指向同一Actor，清理旧的mesh参数绑定", (ReadOnlySpan<(string, object)>)buffer2);
				ActorMeshParameterBindings.Remove(key);
				sceneInteractionMeshParameterBinding2.ClearBinding();
			}
		}
		(string, FName) key2 = (referenceActorKey, checkDynamicFName);
		if (!ActorMeshParameterBindings.TryGetValue(key2, out SceneInteractionMeshParameterBinding value))
		{
			value = new SceneInteractionMeshParameterBinding(this, referenceActorKey, checkDynamicFName);
			ActorMeshParameterBindings[key2] = value;
		}
		return value;
	}

	private void ClearActorMeshParameterBindings()
	{
		foreach (SceneInteractionMeshParameterBinding value in ActorMeshParameterBindings.Values)
		{
			value.ClearBinding();
		}
		ActorMeshParameterBindings.Clear();
	}

	public EKuroSceneInteractionState GetCurrentState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CurrentStateKey.Value;
	}

	private void PlayEffect(BP_EffectActor_C effectActor, string reason)
	{
		if (effectActor == null || !((UnrealObject)effectActor).IsValid())
		{
			return;
		}
		bool isInheritTimeDilation = EffectsInheritTimeDilation?.Contains(effectActor) ?? false;
		effectActor.Play(reason);
		int Handle = 0;
		effectActor.GetHandle(ref Handle);
		int num = Handle;
		if (!EffectSystem.Instance.IsValid(num))
		{
			return;
		}
		if (ActiveEffectInfoMap == null)
		{
			ActiveEffectInfoMap = new Dictionary<int, EffectInfo>();
		}
		if (!ActiveEffectInfoMap.TryGetValue(num, out EffectInfo value))
		{
			value = new EffectInfo(effectActor, isInheritTimeDilation);
			value.EffectId = num;
			ActiveEffectInfoMap.Add(num, value);
		}
		if (value.IsInheritTimeDilation)
		{
			EffectSystem.Instance.SetTimeScale(num, ((AActor)this).CustomTimeDilation);
		}
		value.IsPlaying = false;
		EffectSystem.Instance.AddFinishCallback(num, OnEffectFinishCallback);
		EventSystem.Instance.EmitWithTarget(this, EEventName.OnSceneInteractionEffectPlayStarted, num);
		if (EffectSystem.Instance.IsPlaying(num))
		{
			OnEffectPlayingCallback(ELoadEffectResult.Success, num, arg3: false);
			return;
		}
		EffectSystem.Instance.DynamicRegisterSpawnCallback(num, (ELoadEffectResult result, int handle) =>
		{
			OnEffectPlayingCallback(result, handle, arg3: true);
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual bool CheckAllEffectPlaying()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("CheckAllEffectPlaying"), StaticClass(), ref num, ref num2))
		{
			return CheckAllEffectPlaying_Implementation();
		}
		__CheckAllEffectPlaying_FunctionParams* ptr = (__CheckAllEffectPlaying_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool CheckAllEffectPlaying_Implementation()
	{
		if (ActiveEffectInfoMap == null)
		{
			return false;
		}
		foreach (EffectInfo value in ActiveEffectInfoMap.Values)
		{
			if (!value.IsPlaying)
			{
				return false;
			}
		}
		return true;
	}

	private void StopEffect(BP_EffectActor_C effectActor, string reason, bool immediately)
	{
		if (effectActor != null && ((UnrealObject)effectActor).IsValid())
		{
			effectActor.Stop(reason, immediately);
		}
	}

	private void PlaySequence(ALevelSequenceActor director, SSceneInteractionSequence config, TArray<AActor> bindActors, bool jumpToEnd)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected Obj, but got Unknown
		if (!Active)
		{
			return;
		}
		ULevelSequence? sequence = config.Sequence;
		if (sequence == null || !((UnrealObject)sequence).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("LevelName", LevelName);
			buffer[2] = ("HandleID", HandleId);
			instance.Error((ELogModule)133, (ELogAuthor)73, "[PlaySequence] 配置的Sequence已失效(可能已被GC或所在关卡已卸载), 跳过播放", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!((UnrealObject)this).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", PbDataId);
			buffer2[1] = ("LevelName", LevelName);
			buffer2[2] = ("HandleID", HandleId);
			instance2.Error((ELogModule)133, (ELogAuthor)73, "[PlaySequence] SceneInteractionActor自身已失效, 跳过播放", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		if (DirectorConfigMap == null)
		{
			DirectorConfigMap = new Dictionary<ALevelSequenceActor, SequenceDirectorConfig>();
		}
		DirectorConfigMap[director] = new SequenceDirectorConfig(config);
		((AActor)director).SetActorTickEnabled(true);
		UActorComponent val = ((director != null) ? ((AActor)director).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass())) : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.SetComponentTickEnabled(true);
		}
		GetKuroSceneInteractionActorSystem().SetSequenceWithTargetLevelActor(director, config.Sequence, (AActor)(object)this);
		for (int i = 0; i < bindActors.Num(); i++)
		{
			AActor val2 = bindActors.Get(i);
			if (val2 != null)
			{
				GetKuroSceneInteractionActorSystem().BindActorToLevelSequenceActor(val2, director, UKismetSystemLibrary.GetDisplayName((UObject)(object)val2));
			}
		}
		if (OverrideSeqBindActors != null && OverrideSeqBindActors.Count > 0)
		{
			foreach (KeyValuePair<string, AActor> overrideSeqBindActor in OverrideSeqBindActors)
			{
				string key = overrideSeqBindActor.Key;
				AActor value = overrideSeqBindActor.Value;
				if (((UnrealObject)value).IsValid())
				{
					GetKuroSceneInteractionActorSystem().BindActorToLevelSequenceActor(value, director, key);
				}
			}
		}
		if (director.SequencePlayer == null)
		{
			return;
		}
		MechanismTimelineModel.Instance.RegisterSequenceContext((UMovieSceneSequencePlayer)(object)director.SequencePlayer, new MechanismEventLevelPrefabContext(PbDataId, HandleId));
		IsPlayBack = false;
		if (config.IsLoop)
		{
			if (config.Reverse)
			{
				((UMovieSceneSequencePlayer)director.SequencePlayer).PlayReverseLooping(-1);
			}
			else
			{
				((UMovieSceneSequencePlayer)director.SequencePlayer).PlayLooping(-1);
			}
		}
		else if (config.Reverse)
		{
			((UMovieSceneSequencePlayer)director.SequencePlayer).PlayReverse();
		}
		else
		{
			((UMovieSceneSequencePlayer)director.SequencePlayer).Play();
		}
		if (jumpToEnd)
		{
			FFrameTime frame = (config.Reverse ? ((UMovieSceneSequencePlayer)director.SequencePlayer).GetStartTime().Time : ((UMovieSceneSequencePlayer)director.SequencePlayer).GetEndTime().Time);
			FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
			{
				Frame = frame,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)0
			};
			((UMovieSceneSequencePlayer)director.SequencePlayer).SetPlaybackPosition(playbackPosition);
		}
		((UMovieSceneSequencePlayer)director.SequencePlayer).SetPlayRate(config.PlayRate * ((AActor)this).CustomTimeDilation);
	}

	private void StopSequence(ULevelSequence sequence)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		if (directorBySequence != null)
		{
			((UMovieSceneSequencePlayer)directorBySequence.SequencePlayer).Stop();
			((AActor)directorBySequence).SetActorTickEnabled(false);
			UActorComponent val = ((directorBySequence != null) ? ((AActor)directorBySequence).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass())) : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.SetComponentTickEnabled(false);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void PlayKuroSkeletalMeshDestruction(AActor actor, bool isJumpToEnd)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PlayKuroSkeletalMeshDestruction"), StaticClass(), ref num, ref num2))
		{
			PlayKuroSkeletalMeshDestruction_Implementation(actor, isJumpToEnd);
			return;
		}
		__PlayKuroSkeletalMeshDestruction_FunctionParams* ptr = (__PlayKuroSkeletalMeshDestruction_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->actor = ((actor != null) ? ((UnrealObject)actor).NativePtr : 0);
		ptr->isJumpToEnd = isJumpToEnd;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void PlayKuroSkeletalMeshDestruction_Implementation(AActor actor, bool isJumpToEnd)
	{
		SSceneInteractionActorSkeletalMeshDestructible sSceneInteractionActorSkeletalMeshDestructible = CurrentState?.SkeletalMeshDestructible;
		if (sSceneInteractionActorSkeletalMeshDestructible?.CanPlayDestructionWhenHit != null)
		{
			AKuroDestructibleActor val = (AKuroDestructibleActor)(object)((actor is AKuroDestructibleActor) ? actor : null);
			if (val != null && sSceneInteractionActorSkeletalMeshDestructible.CanPlayDestructionWhenHit.FindIndex(ref val) != -1)
			{
				PlaySkeletalMeshDestruction(val, isJumpToEnd, sSceneInteractionActorSkeletalMeshDestructible.HitInfo);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OverrideKuroDestructibleActorPhysicsVelocity(AKuroDestructibleActor skeletalMeshDestruction)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OverrideKuroDestructibleActorPhysicsVelocity"), StaticClass(), ref num, ref num2))
		{
			OverrideKuroDestructibleActorPhysicsVelocity_Implementation(skeletalMeshDestruction);
			return;
		}
		__OverrideKuroDestructibleActorPhysicsVelocity_FunctionParams* ptr = (__OverrideKuroDestructibleActorPhysicsVelocity_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->skeletalMeshDestruction = ((skeletalMeshDestruction != null) ? ((UnrealObject)skeletalMeshDestruction).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OverrideKuroDestructibleActorPhysicsVelocity_Implementation(AKuroDestructibleActor skeletalMeshDestruction)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
		UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset = skeletalMeshDestruction.KuroDestructibleDestructionAsset;
		if (kuroDestructibleDestructionAsset == null || !kuroDestructibleDestructionAsset.bTrunksKeepLinearVelocity)
		{
			UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset2 = skeletalMeshDestruction.KuroDestructibleDestructionAsset;
			if (kuroDestructibleDestructionAsset2 == null || !kuroDestructibleDestructionAsset2.bTrunksKeepAngularVelocity)
			{
				return;
			}
		}
		if (entityByPbDataId == null || !entityByPbDataId.Valid)
		{
			return;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		BaseActorComponent baseActorComponent = ((Entity)entityByPbDataId.Entity).CheckGetComponent<BaseActorComponent>();
		UStaticMeshComponent proxyMeshComponent = skeletalMeshDestruction.GetProxyMeshComponent();
		if (baseActorComponent == null)
		{
			return;
		}
		AActor? owner = baseActorComponent.Owner;
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass())) : null);
		UPrimitiveComponent val = (UPrimitiveComponent)(object)((obj is UPrimitiveComponent) ? obj : null);
		if (val != null && ((UnrealObject)val).IsValid() && ((USceneComponent)val).IsSimulatingPhysics(default(FName)) && proxyMeshComponent != null && ((UnrealObject)proxyMeshComponent).IsValid())
		{
			UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset3 = skeletalMeshDestruction.KuroDestructibleDestructionAsset;
			if (kuroDestructibleDestructionAsset3 != null && kuroDestructibleDestructionAsset3.bTrunksKeepLinearVelocity)
			{
				((UPrimitiveComponent)proxyMeshComponent).SetPhysicsLinearVelocity(val.GetPhysicsLinearVelocity(default(FName)), false, default(FName));
			}
			UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset4 = skeletalMeshDestruction.KuroDestructibleDestructionAsset;
			if (kuroDestructibleDestructionAsset4 != null && kuroDestructibleDestructionAsset4.bTrunksKeepAngularVelocity)
			{
				((UPrimitiveComponent)proxyMeshComponent).SetPhysicsAngularVelocityInDegrees(val.GetPhysicsAngularVelocityInDegrees(default(FName)), false, default(FName));
			}
		}
	}

	private void PlaySkeletalMeshDestruction(AKuroDestructibleActor skeletalMeshDestruction, bool isJumpToEnd, SSceneInteractionDestructibleInfo? skeletalMeshDestructionConfig)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		if (skeletalMeshDestruction == null || !((UnrealObject)skeletalMeshDestruction).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LevelName", LevelName);
			buffer[1] = ("CurrentState", CurrentState);
			instance.Error((ELogModule)133, (ELogAuthor)73, "可破坏物SceneInteractionActor配置有错", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (isJumpToEnd)
		{
			((AActor)skeletalMeshDestruction).SetActorHiddenInGame(true);
			((AActor)skeletalMeshDestruction).SetActorEnableCollision(false);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("DestructActor:", skeletalMeshDestruction);
		buffer2[1] = ("Location:", ((AActor)skeletalMeshDestruction).K2_GetActorLocation());
		instance2.Info((ELogModule)103, (ELogAuthor)58, "[SceneInteractionActor]PlaySkeletalMeshDestruction", (ReadOnlySpan<(string, object)>)buffer2);
		OverrideKuroDestructibleActorPhysicsVelocity(skeletalMeshDestruction);
		Nullable val = null;
		Nullable val2 = null;
		float num = 1f;
		FVectorDouble value;
		switch (((UnrealScriptStructProxy)(object)skeletalMeshDestructionConfig != (UnrealScriptStructProxy)null) ? TEnumAsByte<BPELevelPrefabDestructibleHitInfo>.op_Implicit(skeletalMeshDestructionConfig.HitType) : BPELevelPrefabDestructibleHitInfo.BPELevelPrefabDestructibleHitInfo_MAX)
		{
		case BPELevelPrefabDestructibleHitInfo.和实体Range组件Overlap的Actor的位置:
			if (RangeOtherActorLocation.HasValue)
			{
				val = RangeOtherActorLocation;
			}
			break;
		case BPELevelPrefabDestructibleHitInfo.和实体Range组件Overlap的Actor的位置和Actor的速度_曲线_:
			if (RangeOtherActorLocation.HasValue)
			{
				val = RangeOtherActorLocation;
			}
			if (RangeOtherActorVelocityProxy != null)
			{
				num = LevelGamePlayUtils.GetValueInCurveFloatRange(skeletalMeshDestructionConfig.ImpulseStrengthFloatRange, (float)RangeOtherActorVelocityProxy.Size());
				val2 = RangeOtherActorVelocityProxy.ToUeVector(false);
			}
			break;
		case BPELevelPrefabDestructibleHitInfo.和实体Range组件Overlap的Actor的位置和Actor的速度_前提有速度_:
			if (RangeOtherActorLocation.HasValue)
			{
				val = RangeOtherActorLocation;
			}
			if (RangeOtherActorVelocityProxy != null)
			{
				val2 = RangeOtherActorVelocityProxy.ToUeVector(false);
				num = (float)RangeOtherActorVelocityProxy.Size();
			}
			break;
		case BPELevelPrefabDestructibleHitInfo.子弹_受击点和地面受击速度_:
			if (HitLocation.HasValue)
			{
				val = HitLocation;
			}
			val2 = HitDirection;
			value = val2.Value;
			num = (float)value.Size();
			break;
		}
		if (!val.HasValue)
		{
			val = HitLocation ?? ((AActor)skeletalMeshDestruction).D_K2_GetActorLocation();
		}
		if (!val2.HasValue)
		{
			val2 = HitDirection;
			value = val2.Value;
			num = (float)value.Size();
		}
		value = val.Value;
		FVectorDouble value2 = val2.Value;
		skeletalMeshDestruction.D_ApplyDamage(1f, ref value, ref value2, num);
	}

	private float? GetActiveSequencePlaybackProgress(ULevelSequence sequence)
	{
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		if (!DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value))
		{
			return null;
		}
		if (value == null)
		{
			return null;
		}
		FFrameTime time = ((UMovieSceneSequencePlayer)val).GetDuration().Time;
		float num = (float)time.FrameNumber.Value + time.SubFrame;
		if (num < 1f)
		{
			return null;
		}
		FFrameTime time2 = ((UMovieSceneSequencePlayer)val).GetStartTime().Time;
		FFrameTime time3 = ((UMovieSceneSequencePlayer)val).GetEndTime().Time;
		float num2 = (float)time2.FrameNumber.Value + time2.SubFrame;
		float num3 = (float)time3.FrameNumber.Value + time3.SubFrame;
		if (num2 > num3)
		{
			return null;
		}
		FFrameTime time4 = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time;
		float num4 = (float)time4.FrameNumber.Value + time4.SubFrame;
		float num5 = 0f;
		num5 = (value.Reverse ? (num3 - num4) : (num4 - num2));
		num5 = MathUtils.Instance.Clamp(num5, num2, num3);
		return MathUtils.Instance.Clamp(num5 / num, 0f, 1f);
	}

	private void SetActiveSequencePlaybackProgress(ULevelSequence sequence, float progress)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Obj, but got Unknown
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid() || !DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value) || value == null)
		{
			return;
		}
		FFrameTime time = ((UMovieSceneSequencePlayer)val).GetDuration().Time;
		float num = (float)time.FrameNumber.Value + time.SubFrame;
		float num2 = num * MathUtils.Instance.Clamp(progress, 0f, 1f);
		if (num < 1f || num2 > num)
		{
			return;
		}
		FFrameTime time2 = ((UMovieSceneSequencePlayer)val).GetStartTime().Time;
		FFrameTime time3 = ((UMovieSceneSequencePlayer)val).GetEndTime().Time;
		float num3 = (float)time2.FrameNumber.Value + time2.SubFrame;
		float num4 = (float)time3.FrameNumber.Value + time3.SubFrame;
		if (!(num3 > num4))
		{
			float num5 = 0f;
			num5 = (value.Reverse ? (num4 - num2) : (num3 + num2));
			num5 = MathUtils.Instance.Clamp(num5, num3, num4);
			int num6 = (int)Math.Floor(num5);
			float subFrame = num5 - (float)num6;
			FFrameTime frame = new FFrameTime
			{
				FrameNumber = new FFrameNumber
				{
					Value = num6
				},
				SubFrame = subFrame
			};
			FFrameTime time4 = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time;
			float num7 = (float)time4.FrameNumber.Value + time4.SubFrame;
			if (!MathUtils.Instance.IsNearlyEqual((double)num7, (double)num5, (double?)0.0001))
			{
				FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
				{
					Frame = frame,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				};
				((UMovieSceneSequencePlayer)val).SetPlaybackPosition(playbackPosition);
			}
		}
	}

	private void SetActorCollisionProfile(TMap<AActor, FCollisionProfileName> profileMap)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (profileMap == null)
		{
			return;
		}
		for (int i = 0; i < profileMap.Num(); i++)
		{
			AActor key = profileMap.GetKey(i);
			FCollisionProfileName valueOrDefault = profileMap.GetValueOrDefault(key);
			if (key == null || (UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("交互物Actor", LevelName);
				buffer[1] = ("碰撞Actor", key);
				buffer[2] = ("碰撞Profile", valueOrDefault);
				instance.Error((ELogModule)133, (ELogAuthor)80, "场景交互物状态机碰撞预设配置不合法, 检查配置", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			UPrimitiveComponent val = null;
			UStaticMeshComponent val2 = null;
			UActorComponent componentByClass = key.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
			val2 = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
			if (val2 == null)
			{
				UActorComponent componentByClass2 = key.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UShapeComponent.StaticClass()));
				val = (UPrimitiveComponent)(object)((componentByClass2 is UShapeComponent) ? componentByClass2 : null);
				if (val == null)
				{
					continue;
				}
			}
			else
			{
				val = (UPrimitiveComponent)(object)val2;
			}
			if (val.GetCollisionProfileName() == valueOrDefault.Name)
			{
				break;
			}
			val.SetCollisionProfileName(valueOrDefault.Name, true);
		}
	}

	public float? GetActiveTagSequencePlaybackProgress(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (!TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			return null;
		}
		ULevelSequence val = sSceneInteractionTags.Sequence?.Sequence;
		if (val == null)
		{
			return null;
		}
		return GetActiveSequencePlaybackProgress(val);
	}

	public void SetActiveTagSequencePlaybackProgress(FGameplayTag tag, float progress)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
			if (val != null)
			{
				SetActiveSequencePlaybackProgress(val, progress);
			}
		}
	}

	public float? GetActiveSequenceDurationTime(ULevelSequence sequence)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		if (!DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value))
		{
			return null;
		}
		if (value == null)
		{
			return null;
		}
		FQualifiedFrameTime duration = ((UMovieSceneSequencePlayer)val).GetDuration();
		float num = (float)duration.Time.FrameNumber.Value + duration.Time.SubFrame;
		if (num < 1f)
		{
			return null;
		}
		float num2 = (float)duration.Rate.Denominator / (float)duration.Rate.Numerator;
		return num * num2;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetActiveSequenceRemainTime(ULevelSequence sequence)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetActiveSequenceRemainTime"), StaticClass(), ref num, ref num2))
		{
			return GetActiveSequenceRemainTime_Implementation(sequence);
		}
		__GetActiveSequenceRemainTime_FunctionParams* ptr = (__GetActiveSequenceRemainTime_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->sequence = ((sequence != null) ? ((UnrealObject)sequence).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetActiveSequenceRemainTime_Implementation(ULevelSequence sequence)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid())
		{
			return 0f;
		}
		if (!DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig _))
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		if (!((UMovieSceneSequencePlayer)val).IsReversed())
		{
			FQualifiedFrameTime endTime = ((UMovieSceneSequencePlayer)val).GetEndTime();
			FQualifiedFrameTime currentTime = ((UMovieSceneSequencePlayer)val).GetCurrentTime();
			num = (float)endTime.Time.FrameNumber.Value + endTime.Time.SubFrame - (float)currentTime.Time.FrameNumber.Value - currentTime.Time.SubFrame;
			num2 = (float)currentTime.Rate.Denominator / (float)currentTime.Rate.Numerator;
		}
		else
		{
			FQualifiedFrameTime startTime = ((UMovieSceneSequencePlayer)val).GetStartTime();
			FQualifiedFrameTime currentTime2 = ((UMovieSceneSequencePlayer)val).GetCurrentTime();
			num = (float)currentTime2.Time.FrameNumber.Value + currentTime2.Time.SubFrame - (float)startTime.Time.FrameNumber.Value - startTime.Time.SubFrame;
			num2 = (float)currentTime2.Rate.Denominator / (float)currentTime2.Rate.Numerator;
		}
		if (num < 1f)
		{
			return 0f;
		}
		return num * num2;
	}

	public float? GetActiveTagSequenceDurationTime(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (!TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			return null;
		}
		ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
		if (val == null)
		{
			return null;
		}
		return GetActiveSequenceDurationTime(val);
	}

	public void SetActiveSequenceDurationTime(ULevelSequence sequence, float durationSecond)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid() || !DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value) || value == null)
		{
			return;
		}
		FQualifiedFrameTime duration = ((UMovieSceneSequencePlayer)val).GetDuration();
		float num = (float)duration.Time.FrameNumber.Value + duration.Time.SubFrame;
		if (!(num < 1f))
		{
			float num2 = (float)duration.Rate.Denominator / (float)duration.Rate.Numerator;
			float num3 = num * num2 / durationSecond;
			if (num3 != 0f && float.IsFinite(num3) && !float.IsNaN(num3) && !MathUtils.Instance.IsNearlyZero((double)num3, (double?)null))
			{
				value.PlayRateOverride = num3;
				((UMovieSceneSequencePlayer)val).SetPlayRate(num3 * ((AActor)this).CustomTimeDilation);
			}
		}
	}

	public void SetActiveTagSequenceDurationTime(FGameplayTag tag, float durationSecond)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
			if (val != null)
			{
				SetActiveSequenceDurationTime(val, durationSecond);
			}
		}
	}

	private void PauseActiveSequence(ULevelSequence sequence)
	{
		ALevelSequenceActor? directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence != null && val != null && ((UnrealObject)val).IsValid() && !((UMovieSceneSequencePlayer)val).IsPaused())
		{
			((UMovieSceneSequencePlayer)val).Pause();
		}
	}

	public void PauseActiveTagSequence(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
			if (val != null)
			{
				PauseActiveSequence(val);
			}
		}
	}

	private void ResumeActiveSequence(ULevelSequence sequence, bool bReverseFromConfig = false)
	{
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid() || !DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value) || value == null)
		{
			return;
		}
		if (((UMovieSceneSequencePlayer)val).IsPlaying())
		{
			((UMovieSceneSequencePlayer)val).Pause();
		}
		value.ReverseOverride = (bReverseFromConfig ? (!value.UeConfig.Reverse) : value.UeConfig.Reverse);
		if (value.Reverse)
		{
			if (value.IsLoop)
			{
				((UMovieSceneSequencePlayer)val).PlayReverseLooping(-1);
			}
			else
			{
				((UMovieSceneSequencePlayer)val).PlayReverse();
			}
		}
		else if (value.IsLoop)
		{
			((UMovieSceneSequencePlayer)val).PlayLooping(-1);
		}
		else
		{
			((UMovieSceneSequencePlayer)val).Play();
		}
	}

	public void ResumeActiveTagSequence(FGameplayTag tag, bool bReverseFromConfig = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
			if (val != null)
			{
				ResumeActiveSequence(val, bReverseFromConfig);
			}
		}
	}

	public bool? GetIsActiveSequencePlayReverseFromConfig(ULevelSequence sequence)
	{
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		if (!DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value))
		{
			return null;
		}
		if (value == null)
		{
			return null;
		}
		return value.Reverse != value.UeConfig.Reverse;
	}

	public bool? GetIsActiveTagSequencePlayReverseFromConfig(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (!TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			return null;
		}
		ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
		if (val == null)
		{
			return null;
		}
		return GetIsActiveSequencePlayReverseFromConfig(val);
	}

	private void PlayActiveSequenceTo(ULevelSequence sequence, float progress, bool bReverseFromConfig = false)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		ALevelSequenceActor directorBySequence = GetDirectorBySequence(sequence);
		ULevelSequencePlayer val = ((directorBySequence != null) ? directorBySequence.SequencePlayer : null);
		if (directorBySequence == null || val == null || !((UnrealObject)val).IsValid() || !DirectorConfigMap.TryGetValue(directorBySequence, out SequenceDirectorConfig value) || value == null)
		{
			return;
		}
		FFrameTime time = ((UMovieSceneSequencePlayer)val).GetDuration().Time;
		float num = (float)time.FrameNumber.Value + time.SubFrame;
		float num2 = num * MathUtils.Instance.Clamp(progress, 0f, 1f);
		if (num < 1f || num2 > num)
		{
			return;
		}
		FFrameTime time2 = ((UMovieSceneSequencePlayer)val).GetStartTime().Time;
		FFrameTime time3 = ((UMovieSceneSequencePlayer)val).GetEndTime().Time;
		float num3 = (float)time2.FrameNumber.Value + time2.SubFrame;
		float num4 = (float)time3.FrameNumber.Value + time3.SubFrame;
		if (!(num3 > num4))
		{
			float num5 = 0f;
			value.ReverseOverride = (bReverseFromConfig ? (!value.UeConfig.Reverse) : value.UeConfig.Reverse);
			num5 = (value.Reverse ? (num4 - num2) : (num3 + num2));
			num5 = MathUtils.Instance.Clamp(num5, num3, num4);
			int num6 = (int)Math.Floor(num5);
			float subFrame = num5 - (float)num6;
			FFrameTime frame = new FFrameTime
			{
				FrameNumber = new FFrameNumber
				{
					Value = num6
				},
				SubFrame = subFrame
			};
			FFrameTime time4 = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time;
			float num7 = (float)time4.FrameNumber.Value + time4.SubFrame;
			if (!MathUtils.Instance.IsNearlyEqual((double)num7, (double)num5, (double?)0.0001))
			{
				FMovieSceneSequencePlaybackParams val2 = new FMovieSceneSequencePlaybackParams
				{
					Frame = frame,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				};
				((UMovieSceneSequencePlayer)val).PlayTo_Circle(val2, false, !value.Reverse);
			}
		}
	}

	public void PlayActiveTagSequenceTo(FGameplayTag tag, float progress, bool bReverseFromConfig = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			ULevelSequence val = sSceneInteractionTags?.Sequence?.Sequence;
			if (val != null)
			{
				PlayActiveSequenceTo(val, progress, bReverseFromConfig);
			}
		}
	}

	public void PlayState(SSceneInteractionitem state, SSceneInteractionitem? lastState, bool jumpToEnd, EKuroSceneInteractionState targetState)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)state != (UnrealScriptStructProxy)null)
		{
			PlayStateSequence(state, jumpToEnd);
			PlayStateMontage(state, lastState);
			PlayStateEffect(state);
			PlayStateMaterialController(state, jumpToEnd);
			PlayStateCharMaterialControllerNew(state);
			PlayStateCrossStateEffects(state);
			PostStateAkEvent(state, jumpToEnd);
			SetStateActorShow(state);
			SetStateActorHide(state);
			PlayStateBasedEffect(state, targetState);
			PlayStateSkeletalMeshDestruction(state, jumpToEnd);
			PlayStateBpMaterialRuntimeParUpdate(state);
			SetStateActorCollisionProfile(state, lastState);
			CurrentState = state;
			IsAbpAnimPlayEnd = false;
		}
	}

	private void PlayStateSequence(SSceneInteractionitem state, bool jumpToEnd)
	{
		if (state.Sequence.Sequence != null)
		{
			ULevelSequencePlayer? activeSequencePlayer = ActiveSequencePlayer;
			UMovieSceneSequence obj = ((activeSequencePlayer != null) ? ((UMovieSceneSequencePlayer)activeSequencePlayer).Sequence : null);
			ULevelSequence val = (ULevelSequence)(object)((obj is ULevelSequence) ? obj : null);
			if (val != null && val != state.Sequence.Sequence)
			{
				StopSequence(val);
			}
			ALevelSequenceActor val2 = CreateDirectorBySequence(state.Sequence.Sequence);
			if (val2 != null)
			{
				ActiveSequencePlayer = val2.SequencePlayer;
				PlaySequence(val2, state.Sequence, state.Actors, jumpToEnd);
			}
		}
	}

	private void PlayStateMontage(SSceneInteractionitem state, SSceneInteractionitem? lastState)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (state.AnimMontage.SkeletalMesh == null || state.AnimMontage.Montage == null || (lastState?.AnimMontage.Montage != null && lastState.AnimMontage.Montage == state.AnimMontage.Montage))
		{
			return;
		}
		if (SkeletalMontageConfigMap == null)
		{
			SkeletalMontageConfigMap = new Dictionary<ASkeletalMeshActor, SkeletalMontageConfig>();
		}
		if (!SkeletalMontageConfigMap.TryGetValue(state.AnimMontage.SkeletalMesh, out SkeletalMontageConfig value))
		{
			value = new SkeletalMontageConfig(state.AnimMontage, 0, pendingCompHiddenInGame: false, (EVisibilityBasedAnimTickOption)3);
			SkeletalMontageConfigMap[state.AnimMontage.SkeletalMesh] = value;
		}
		USkeletalMeshComponent skeletalMeshComponent = state.AnimMontage.SkeletalMesh.SkeletalMeshComponent;
		if ((UnrealScriptStructProxy)(object)lastState == (UnrealScriptStructProxy)null || ((AActor)state.AnimMontage.SkeletalMesh).bHidden || ((USceneComponent)skeletalMeshComponent).bHiddenInGame)
		{
			if (!value.IsPendingApplyProps())
			{
				value.PendingCompHiddenInGame = ((USceneComponent)skeletalMeshComponent).bHiddenInGame;
				value.PendingCompVisibilityBasedAnimTickOption = ((USkinnedMeshComponent)skeletalMeshComponent).VisibilityBasedAnimTickOption;
			}
			value.PendingFrameCount = 2;
			((USkinnedMeshComponent)skeletalMeshComponent).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
			((USceneComponent)skeletalMeshComponent).SetHiddenInGame(true, false);
		}
		if (skeletalMeshComponent.GetAnimationMode() == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)0))
		{
			UAnimInstance animInstance = skeletalMeshComponent.GetAnimInstance();
			if (animInstance == null)
			{
				skeletalMeshComponent.PlayAnimation((UAnimationAsset)(object)state.AnimMontage.Montage, state.AnimMontage.Loop);
				skeletalMeshComponent.SetPlayRate(state.AnimMontage.PlayRate * ((AActor)this).CustomTimeDilation);
			}
			else if (animInstance is ABP_LevelPrefabDaiyu_C aBP_LevelPrefabDaiyu_C)
			{
				aBP_LevelPrefabDaiyu_C.SetState(state.Name);
				aBP_LevelPrefabDaiyu_C.SetPlayRate(((AActor)this).CustomTimeDilation);
			}
			else
			{
				animInstance.Montage_Play(state.AnimMontage.Montage, state.AnimMontage.PlayRate * ((AActor)this).CustomTimeDilation, (EMontagePlayReturnType)0, 0f, true);
			}
		}
		else
		{
			skeletalMeshComponent.PlayAnimation((UAnimationAsset)(object)state.AnimMontage.Montage, state.AnimMontage.Loop);
			skeletalMeshComponent.SetPlayRate(state.AnimMontage.PlayRate * ((AActor)this).CustomTimeDilation);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void ApplyAnimOptimizationParams(bool bUseDistanceMap = true)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ApplyAnimOptimizationParams"), StaticClass(), ref num, ref num2))
		{
			ApplyAnimOptimizationParams_Implementation(bUseDistanceMap);
			return;
		}
		__ApplyAnimOptimizationParams_FunctionParams* ptr = (__ApplyAnimOptimizationParams_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->bUseDistanceMap = bUseDistanceMap;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ApplyAnimOptimizationParams_Implementation(bool bUseDistanceMap = true)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (AllSkeletalMeshActors == null)
		{
			return;
		}
		bool flag = Info.Instance.IsMobilePlatform();
		FAnimUpdateRateParameters val = new FAnimUpdateRateParameters();
		for (int i = 0; i < AllSkeletalMeshActors.Num(); i++)
		{
			ASkeletalMeshActor val2 = AllSkeletalMeshActors.Get(i);
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)133, (ELogAuthor)32, "AllSkeletalMeshActors中有空的值，请找对应策划进行修改", new ReadOnlySpan<(string, object)>(("LevelName", (object)LevelName)));
				continue;
			}
			USkeletalMeshComponent skeletalMeshComponent = val2.SkeletalMeshComponent;
			if (skeletalMeshComponent == null)
			{
				continue;
			}
			int num = ((USkinnedMeshComponent)skeletalMeshComponent).LODInfo.Num();
			if (bUseDistanceMap)
			{
				val.bShouldUseDistanceMap = true;
				val.BaseVisibleDistanceThresholds.Empty(true);
				val.BaseVisibleDistanceThresholds.Add((float)(flag ? 500 : 800));
				val.BaseVisibleDistanceThresholds.Add((float)(flag ? 1000 : 1500));
				val.BaseVisibleDistanceThresholds.Add((float)(flag ? 1500 : 4000));
				val.BaseVisibleDistanceThresholds.Add((float)(flag ? 2000 : 5000));
				val.BaseVisibleDistanceThresholds.Add((float)(flag ? 3000 : 8000));
			}
			else
			{
				val.bShouldUseLodMap = true;
				val.LODToFrameSkipMap.Empty(0);
				for (int j = 0; j < num; j++)
				{
					int num2 = ((j >= 2) ? (j - 1) : 0);
					val.LODToFrameSkipMap.Add(j, num2);
				}
			}
			val.BaseNonRenderedUpdateRate = (flag ? 15 : 8);
			val.MaxEvalRateForInterpolation = 8;
			((USkinnedMeshComponent)skeletalMeshComponent).SetAnimUpdateRateParameters(ref val);
			((USkinnedMeshComponent)skeletalMeshComponent).bEnableUpdateRateOptimizations = true;
			((USkinnedMeshComponent)skeletalMeshComponent).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
			skeletalMeshComponent.bUpdateOverlapsOnAnimationFinalize = false;
		}
	}

	private void PlayStateEffect(SSceneInteractionitem state)
	{
		if (state.Effects == null)
		{
			return;
		}
		for (int i = 0; i < state.Effects.Num(); i++)
		{
			PendingStateEffects.Add(state.Effects.Get(i));
		}
		Ticker val = TickSystem.Instance.Add((Action<float>)((float delay) =>
		{
			if (((UnrealObject)this).IsValid())
			{
				PendingPlayStateEffect();
			}
		}), "SceneInteractionActor.PendingStateEffectTick", (ETickingGroup)0, true, 0, false);
		if (val != null)
		{
			PendingStateEffectTickId = val.Id;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void PendingPlayStateEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PendingPlayStateEffect"), StaticClass(), ref num, ref num2))
		{
			PendingPlayStateEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void PendingPlayStateEffect_Implementation()
	{
		if (PendingStateEffects.Count == 0)
		{
			RemovePendingStateEffectTick();
			if (CheckAllEffectPlaying())
			{
				EventSystem.Instance.Emit(EEventName.OnSceneInteractionAllEffectPlaying, HandleId);
			}
			return;
		}
		BP_EffectActor_C bP_EffectActor_C = PendingStateEffects[0];
		PendingStateEffects.RemoveAt(0);
		if (bP_EffectActor_C != null)
		{
			PlayEffect(bP_EffectActor_C, "[SceneInteractionActor.PendingPlayStateEffect]");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void RemovePendingStateEffectTick()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemovePendingStateEffectTick"), StaticClass(), ref num, ref num2))
		{
			RemovePendingStateEffectTick_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemovePendingStateEffectTick_Implementation()
	{
		if (PendingStateEffectTickId != -1)
		{
			TickSystem.Instance.Remove(PendingStateEffectTickId);
			PendingStateEffectTickId = -1;
		}
	}

	private void PlayStateMaterialController(SSceneInteractionitem state, bool jumpToEnd)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TArray<SSceneInteractionMaterialController> materialControllers = state.MaterialControllers;
		if (materialControllers == null)
		{
			return;
		}
		for (int i = 0; i < materialControllers.Num(); i++)
		{
			if (materialControllers.Get(i).Materials != null)
			{
				UMaterialInstance materials = materialControllers.Get(i).Materials;
				TArray<AActor> actors = materialControllers.Get(i).Actors;
				for (int j = 0; j < actors.Num(); j++)
				{
					TArray<UActorComponent> val = actors.Get(j).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
					for (int k = 0; k < val.Num(); k++)
					{
						UActorComponent val2 = val.Get(k);
						UStaticMeshComponent val3 = (UStaticMeshComponent)(object)((val2 is UStaticMeshComponent) ? val2 : null);
						if (!materialControllers.Get(i).IsRevertMaterial)
						{
							if (RevertMaterialComponentsMaps == null)
							{
								RevertMaterialComponentsMaps = new Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>();
							}
							if (!RevertMaterialComponentsMaps.ContainsKey(val3))
							{
								RevertMaterialComponentsMaps[val3] = new Dictionary<int, UMaterialInterface>();
							}
						}
						int numMaterials = ((UPrimitiveComponent)val3).GetNumMaterials();
						TArray<UMaterialInterface> materials2 = ((UMeshComponent)val3).GetMaterials();
						for (int l = 0; l < numMaterials; l++)
						{
							if (!materialControllers.Get(i).IsRevertMaterial && RevertMaterialComponentsMaps != null)
							{
								RevertMaterialComponentsMaps[val3][l] = materials2.Get(l);
							}
							((UPrimitiveComponent)val3).SetMaterial(l, (UMaterialInterface)(object)materials);
						}
					}
				}
			}
			SSceneInteractionMaterialController sSceneInteractionMaterialController = materialControllers.Get(i);
			for (int m = 0; m < sSceneInteractionMaterialController.Actors.Num(); m++)
			{
				if (sSceneInteractionMaterialController.Actors.Get(m) == null || sSceneInteractionMaterialController.Data == null)
				{
					continue;
				}
				sSceneInteractionMaterialController.TailIndex = ItemMaterialManager.Instance.AddMaterialData(sSceneInteractionMaterialController.Actors.Get(m), sSceneInteractionMaterialController.Data);
				materialControllers.Set(i, ref sSceneInteractionMaterialController);
				if (ItemMaterialManager.Instance.AllActorControllerInfoMap != null && ItemMaterialManager.Instance.AllActorControllerInfoMap.TryGetValue((int)sSceneInteractionMaterialController.TailIndex, out ItemMaterialActorController value))
				{
					EffectLifeTimeController effectLifeTimeController = value?.GetLifeTimeController();
					if (jumpToEnd)
					{
						effectLifeTimeController?.JumpToEnd();
						value?.UpdateParameters(forceUpdate: true);
					}
				}
			}
		}
	}

	private void PlayStateCharMaterialControllerNew(SSceneInteractionitem state)
	{
		PD_CharacterControllerDataGroup_C? characterDataGroupForOrgan = state.CharacterDataGroupForOrgan;
		if (characterDataGroupForOrgan != null && ((UnrealObject)characterDataGroupForOrgan).IsValid() && CharRenderingComponents != null)
		{
			List<CharRenderingComponent> list = new List<CharRenderingComponent>(CharRenderingComponents.Keys);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				int value = list[i].AddMaterialControllerDataGroup((UObject?)(object)state.CharacterDataGroupForOrgan);
				CharRenderingComponents[list[i]] = value;
			}
		}
	}

	private void PlayTagCharMaterialControllerNew(SSceneInteractionTags interactionTags)
	{
		PD_CharacterControllerDataGroup_C characterDataGroupForOrgan = interactionTags.CharacterDataGroupForOrgan;
		if (characterDataGroupForOrgan == null || !((UnrealObject)characterDataGroupForOrgan).IsValid() || CharRenderingComponents == null)
		{
			return;
		}
		List<CharRenderingComponent> list = new List<CharRenderingComponent>(CharRenderingComponents.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			int num = list[i].AddMaterialControllerDataGroup((UObject?)(object)characterDataGroupForOrgan);
			CharRenderingComponents[list[i]] = num;
			if (TagCharDaHandleList == null)
			{
				TagCharDaHandleList = new List<int>();
			}
			TagCharDaHandleList.Add(num);
		}
	}

	private void PlayStateCrossStateEffects(SSceneInteractionitem state)
	{
		if (state.CrossStateEffects == null)
		{
			return;
		}
		HashSet<BP_EffectActor_C> hashSet = new HashSet<BP_EffectActor_C>();
		for (int i = 0; i < state.CrossStateEffects.Num(); i++)
		{
			SSceneInteractionCrossStateEffect sSceneInteractionCrossStateEffect = state.CrossStateEffects.Get(i);
			if ((UnrealScriptStructProxy)(object)sSceneInteractionCrossStateEffect == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			BP_EffectActor_C? effect = sSceneInteractionCrossStateEffect.Effect;
			if (effect != null && ((UnrealObject)effect).IsValid())
			{
				BP_EffectActor_C effect2 = sSceneInteractionCrossStateEffect.Effect;
				hashSet.Add(effect2);
				int Handle = 0;
				effect2.GetHandle(ref Handle);
				int num = Handle;
				if (!EffectSystem.Instance.IsValid(num))
				{
					PendingCrossStateEffects[effect2] = sSceneInteractionCrossStateEffect.EffectExtraState;
					continue;
				}
				int effectExtraState = sSceneInteractionCrossStateEffect.EffectExtraState;
				EffectSystem.Instance.SetEffectExtraState(num, effectExtraState);
			}
		}
		if (CrossStateEffectActors != null)
		{
			foreach (BP_EffectActor_C crossStateEffectActor in CrossStateEffectActors)
			{
				if (!hashSet.Contains(crossStateEffectActor))
				{
					if (PendingCrossStateEffects.ContainsKey(crossStateEffectActor))
					{
						PendingCrossStateEffects.Remove(crossStateEffectActor);
					}
					StopEffect(crossStateEffectActor, "[SceneInteractionActor.PlayStateCrossStateEffects]", immediately: false);
				}
			}
		}
		if (PendingCrossStateEffects.Count <= 0 || PendingCrossStateEffectTickId != -1)
		{
			return;
		}
		Ticker val = TickSystem.Instance.Add((Action<float>)((float delayTime) =>
		{
			if (((UnrealObject)this).IsValid())
			{
				PendingPlayCrossStateEffect();
			}
		}), "SceneInteractionActor.PendingCrossStateEffectTick", (ETickingGroup)0, true, 0, false);
		if (val != null)
		{
			PendingCrossStateEffectTickId = val.Id;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void PendingPlayCrossStateEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PendingPlayCrossStateEffect"), StaticClass(), ref num, ref num2))
		{
			PendingPlayCrossStateEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void PendingPlayCrossStateEffect_Implementation()
	{
		if (PendingCrossStateEffects.Count == 0)
		{
			RemovePendingCrossStateEffectTick();
			if (CheckAllEffectPlaying())
			{
				EventSystem.Instance.Emit(EEventName.OnSceneInteractionAllEffectPlaying, HandleId);
			}
			return;
		}
		Dictionary<BP_EffectActor_C, int>.Enumerator enumerator = PendingCrossStateEffects.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<BP_EffectActor_C, int> current = enumerator.Current;
			BP_EffectActor_C key = current.Key;
			int value = current.Value;
			PendingCrossStateEffects.Remove(key);
			PlayEffect(key, "[SceneInteractionActor.PendingPlayCrossStateEffect]");
			int Handle = 0;
			key.GetHandle(ref Handle);
			int effectId = Handle;
			EffectSystem.Instance.SetEffectExtraState(effectId, value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void RemovePendingCrossStateEffectTick()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemovePendingCrossStateEffectTick"), StaticClass(), ref num, ref num2))
		{
			RemovePendingCrossStateEffectTick_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemovePendingCrossStateEffectTick_Implementation()
	{
		if (PendingCrossStateEffectTickId != -1)
		{
			TickSystem.Instance.Remove(PendingCrossStateEffectTickId);
			PendingCrossStateEffectTickId = -1;
		}
	}

	private void PlayStateSkeletalMeshDestruction(SSceneInteractionitem state, bool isJumpToEnd)
	{
		int num = state.SkeletalMeshDestructible.PlayDestructionAllImmediately.Num();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				AKuroDestructibleActor skeletalMeshDestruction = state.SkeletalMeshDestructible.PlayDestructionAllImmediately.Get(i);
				PlaySkeletalMeshDestruction(skeletalMeshDestruction, isJumpToEnd, state.SkeletalMeshDestructible.HitInfo);
			}
		}
	}

	private void PlayTagSkeletalMeshDestruction(SSceneInteractionTags interactionTags, bool isJumpToEnd)
	{
		TArray<AKuroDestructibleActor> skeletalMeshDestructibleActors = interactionTags.SkeletalMeshDestructibleActors;
		if (skeletalMeshDestructibleActors != null)
		{
			int i = 0;
			for (int num = skeletalMeshDestructibleActors.Num(); i < num; i++)
			{
				AKuroDestructibleActor skeletalMeshDestruction = skeletalMeshDestructibleActors.Get(i);
				PlaySkeletalMeshDestruction(skeletalMeshDestruction, isJumpToEnd, interactionTags.HitInfo);
			}
		}
	}

	private void PlayTagSequence(SSceneInteractionTags interactionTags, bool jumpToEnd)
	{
		SSceneInteractionSequence sequence = interactionTags.Sequence;
		if ((UnrealScriptStructProxy)(object)sequence == (UnrealScriptStructProxy)null)
		{
			return;
		}
		ULevelSequence sequence2 = sequence.Sequence;
		if (sequence2 != null)
		{
			ALevelSequenceActor val = CreateDirectorBySequence(sequence2);
			if (val != null)
			{
				PlaySequence(val, sequence, interactionTags.Actors, jumpToEnd);
			}
		}
	}

	private void StopTagSequence(SSceneInteractionTags interactionTags)
	{
		ULevelSequence val = interactionTags.Sequence?.Sequence;
		if (val != null)
		{
			StopSequence(val);
		}
	}

	public void PlayTagEffect(FGameplayTag tag, SSceneInteractionTags interactionTags)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		TArray<BP_EffectActor_C> effects = interactionTags.Effects;
		if (effects == null)
		{
			return;
		}
		List<BP_EffectActor_C> list = new List<BP_EffectActor_C>();
		int num = effects.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add(effects.Get(i));
		}
		PendingTagEffects[tag] = list;
		if (PendingTagEffectTickId != -1 && TickSystem.Instance.Has(PendingTagEffectTickId))
		{
			TickSystem.Instance.Remove(PendingTagEffectTickId);
			PendingTagEffectTickId = -1;
		}
		Ticker val = TickSystem.Instance.Add((Action<float>)((float _) =>
		{
			if (((UnrealObject)this).IsValid())
			{
				PendingPlayTagEffect();
			}
		}), "SceneInteractionActor.PendingTagEffectTick", (ETickingGroup)0, true, 0, false);
		if (val != null)
		{
			PendingTagEffectTickId = val.Id;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void PendingPlayTagEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PendingPlayTagEffect"), StaticClass(), ref num, ref num2))
		{
			PendingPlayTagEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void PendingPlayTagEffect_Implementation()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (PendingTagEffects.Count == 0)
		{
			RemovePendingTagEffectTick();
			if (CheckAllEffectPlaying() && ((UnrealObject)this).IsValid())
			{
				EventSystem.Instance.Emit(EEventName.OnSceneInteractionAllEffectPlaying, HandleId);
			}
			return;
		}
		List<FGameplayTag> list = new List<FGameplayTag>();
		List<BP_EffectActor_C> list2 = null;
		foreach (KeyValuePair<FGameplayTag, List<BP_EffectActor_C>> pendingTagEffect in PendingTagEffects)
		{
			FGameplayTag key = pendingTagEffect.Key;
			List<BP_EffectActor_C> value = pendingTagEffect.Value;
			if (value.Count == 0)
			{
				list.Add(key);
				continue;
			}
			list2 = value;
			break;
		}
		foreach (FGameplayTag item in list)
		{
			PendingTagEffects.Remove(item);
		}
		if (list2 == null || list2.Count == 0)
		{
			RemovePendingTagEffectTick();
			return;
		}
		BP_EffectActor_C bP_EffectActor_C = list2[0];
		list2.RemoveAt(0);
		if (bP_EffectActor_C != null)
		{
			PlayEffect(bP_EffectActor_C, "[SceneInteractionActor.PendingPlayTagEffect]");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void RemovePendingTagEffectTick()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemovePendingTagEffectTick"), StaticClass(), ref num, ref num2))
		{
			RemovePendingTagEffectTick_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemovePendingTagEffectTick_Implementation()
	{
		if (PendingTagEffectTickId != -1)
		{
			TickSystem.Instance.Remove(PendingTagEffectTickId);
			PendingTagEffectTickId = -1;
		}
	}

	public void StopTagEffect(FGameplayTag tag, SSceneInteractionTags? interactionTags)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PendingTagEffects.Remove(tag);
		TArray<BP_EffectActor_C> val = interactionTags?.Effects;
		if (val != null)
		{
			int num = val.Num();
			for (int i = 0; i < num; i++)
			{
				StopEffect(val.Get(i), "[SceneInteractionActor.StopTagEffect]", immediately: false);
			}
		}
		TArray<BP_EffectActor_C> val2 = interactionTags?.EndEffects;
		if (val2 != null)
		{
			int num2 = val2.Num();
			for (int j = 0; j < num2; j++)
			{
				PlayEffect(val2.Get(j), "[SceneInteractionActor.StopTagEffect:PlayingEndEffects]");
			}
		}
	}

	public void PlayTagMaterialController(SSceneInteractionTags interactionTags)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		TArray<SSceneInteractionMaterialController> materialControllers = interactionTags.MaterialControllers;
		if (materialControllers == null)
		{
			return;
		}
		int num = materialControllers.Num();
		for (int i = 0; i < num; i++)
		{
			SSceneInteractionMaterialController sSceneInteractionMaterialController = materialControllers.Get(i);
			UMaterialInstance materials = sSceneInteractionMaterialController.Materials;
			TArray<AActor> actors = sSceneInteractionMaterialController.Actors;
			int num2 = actors.Num();
			if (materials != null)
			{
				for (int j = 0; j < num2; j++)
				{
					AActor val = actors.Get(j);
					TArray<AActor> val2 = new TArray<AActor>();
					val.GetAttachedActors(ref val2, true);
					for (int k = 0; k < val2.Num(); k++)
					{
						TArray<UActorComponent> val3 = val2.Get(k).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
						int num3 = val3.Num();
						for (int l = 0; l < num3; l++)
						{
							UActorComponent val4 = val3.Get(l);
							UStaticMeshComponent val5 = (UStaticMeshComponent)(object)((val4 is UStaticMeshComponent) ? val4 : null);
							if (!sSceneInteractionMaterialController.IsRevertMaterial)
							{
								if (RevertMaterialComponentsMaps == null)
								{
									RevertMaterialComponentsMaps = new Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>();
								}
								if (!RevertMaterialComponentsMaps.ContainsKey(val5))
								{
									RevertMaterialComponentsMaps[val5] = new Dictionary<int, UMaterialInterface>();
								}
							}
							int numMaterials = ((UPrimitiveComponent)val5).GetNumMaterials();
							TArray<UMaterialInterface> materials2 = ((UMeshComponent)val5).GetMaterials();
							for (int m = 0; m < numMaterials; m++)
							{
								if (!sSceneInteractionMaterialController.IsRevertMaterial && RevertMaterialComponentsMaps != null)
								{
									RevertMaterialComponentsMaps[val5][m] = materials2.Get(m);
								}
								((UPrimitiveComponent)val5).SetMaterial(m, (UMaterialInterface)(object)materials);
							}
						}
					}
					TArray<UActorComponent> val6 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
					int num4 = val6.Num();
					for (int n = 0; n < num4; n++)
					{
						UActorComponent val7 = val6.Get(n);
						UStaticMeshComponent val8 = (UStaticMeshComponent)(object)((val7 is UStaticMeshComponent) ? val7 : null);
						if (!sSceneInteractionMaterialController.IsRevertMaterial)
						{
							if (RevertMaterialComponentsMaps == null)
							{
								RevertMaterialComponentsMaps = new Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>();
							}
							if (!RevertMaterialComponentsMaps.ContainsKey(val8))
							{
								RevertMaterialComponentsMaps[val8] = new Dictionary<int, UMaterialInterface>();
							}
						}
						int numMaterials2 = ((UPrimitiveComponent)val8).GetNumMaterials();
						TArray<UMaterialInterface> materials3 = ((UMeshComponent)val8).GetMaterials();
						for (int num5 = 0; num5 < numMaterials2; num5++)
						{
							if (!sSceneInteractionMaterialController.IsRevertMaterial && RevertMaterialComponentsMaps != null)
							{
								RevertMaterialComponentsMaps[val8][num5] = materials3.Get(num5);
							}
							((UPrimitiveComponent)val8).SetMaterial(num5, (UMaterialInterface)(object)materials);
						}
					}
				}
			}
			for (int num6 = 0; num6 < num2; num6++)
			{
				AActor val9 = actors.Get(num6);
				ItemMaterialControllerActorData data = sSceneInteractionMaterialController.Data;
				if (val9 != null && data != null)
				{
					sSceneInteractionMaterialController.TailIndex = ItemMaterialManager.Instance.AddMaterialData(val9, data);
					materialControllers.Set(i, ref sSceneInteractionMaterialController);
				}
			}
		}
	}

	public void StopTagMaterialController(SSceneInteractionTags interactionTags)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TArray<SSceneInteractionMaterialController> materialControllers = interactionTags.MaterialControllers;
		if (materialControllers == null)
		{
			return;
		}
		int num = materialControllers.Num();
		for (int i = 0; i < num; i++)
		{
			SSceneInteractionMaterialController sSceneInteractionMaterialController = materialControllers.Get(i);
			if (sSceneInteractionMaterialController.IsRevertMaterial)
			{
				if (sSceneInteractionMaterialController.Materials != null)
				{
					TArray<AActor> actors = sSceneInteractionMaterialController.Actors;
					int num2 = actors.Num();
					for (int j = 0; j < num2; j++)
					{
						TArray<UActorComponent> val = actors.Get(j).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
						int num3 = val.Num();
						for (int k = 0; k < num3; k++)
						{
							UActorComponent val2 = val.Get(k);
							UStaticMeshComponent val3 = (UStaticMeshComponent)(object)((val2 is UStaticMeshComponent) ? val2 : null);
							int numMaterials = ((UPrimitiveComponent)val3).GetNumMaterials();
							for (int l = 0; l < numMaterials; l++)
							{
								UMaterialInterface value = null;
								if (RevertMaterialComponentsMaps != null && RevertMaterialComponentsMaps.TryGetValue(val3, out Dictionary<int, UMaterialInterface> value2))
								{
									value2?.TryGetValue(l, out value);
								}
								((UPrimitiveComponent)val3).SetMaterial(l, value);
							}
						}
					}
				}
				if ((UnrealScriptStructProxy)(object)CurrentState != (UnrealScriptStructProxy)null)
				{
					PlayStateMaterialController(CurrentState, jumpToEnd: true);
				}
			}
			if (sSceneInteractionMaterialController.Actors == null)
			{
				continue;
			}
			int num4 = sSceneInteractionMaterialController.Actors.Num();
			for (int m = 0; m < num4; m++)
			{
				int num5 = (int)sSceneInteractionMaterialController.TailIndex - m;
				if (ItemMaterialManager.Instance.AllActorControllerInfoMap != null && ItemMaterialManager.Instance.AllActorControllerInfoMap.ContainsKey(num5))
				{
					ItemMaterialManager.Instance.DisableActorData(num5);
				}
			}
		}
	}

	private void PostTagAkEvent(FGameplayTag tag, SSceneInteractionTags interactionTags, bool jumpToEnd)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (PlayingTagAkEventHandle == null)
		{
			PlayingTagAkEventHandle = new Dictionary<FGameplayTag, int>();
		}
		SSceneInteractionAudio akEvent = interactionTags.AkEvent;
		UAkAudioEvent akEvent2 = akEvent.AkEvent;
		if (akEvent2 != null && !(!akEvent2.IsInfinite & jumpToEnd))
		{
			if (akEvent.AutoMerge)
			{
				PostAutoMergeEvent(((UnrealUObject)akEvent2).GetName(), GameplayTagExtensions.TagId(tag), akEvent.IsFollow);
			}
			else
			{
				PostTagEvent(((UnrealUObject)akEvent2).GetName(), tag, akEvent.IsFollow);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void PostAutoMergeEvent(string eventName, float tagId, bool follow)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PostAutoMergeEvent"), StaticClass(), ref num, ref num2))
		{
			PostAutoMergeEvent_Implementation(eventName, tagId, follow);
			return;
		}
		__PostAutoMergeEvent_FunctionParams* ptr = (__PostAutoMergeEvent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->eventName), eventName);
		ptr->tagId = tagId;
		ptr->follow = follow;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void PostAutoMergeEvent_Implementation(string eventName, float tagId, bool follow)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!AkEventPostHandle.ContainsKey((int)tagId))
		{
			int num = EffectAudioController.Instance.AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(eventName), follow ? OneOf<AActor, FTransformDouble>.op_Implicit((AActor)(object)this) : OneOf<AActor, FTransformDouble>.op_Implicit(((AActor)this).D_GetTransform()), null, null, () =>
			{
				AkEventPostHandle.Remove((int)tagId);
			}, !follow);
			if (num != 0)
			{
				AkEventPostHandle[(int)tagId] = num;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void PostTagEvent(string eventName, FGameplayTag tag, bool follow)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PostTagEvent"), StaticClass(), ref num, ref num2))
		{
			PostTagEvent_Implementation(eventName, tag, follow);
			return;
		}
		__PostTagEvent_FunctionParams* ptr = (__PostTagEvent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->eventName), eventName);
		Unsafe.Write(&ptr->tag, tag);
		ptr->follow = follow;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void PostTagEvent_Implementation(string eventName, FGameplayTag tag, bool follow)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (PlayingTagAkEventHandle != null && !PlayingTagAkEventHandle.ContainsKey(tag))
		{
			int num = (follow ? AudioSystem.Instance.PostEvent(eventName, (AActor)(object)this, (Nullable)null) : AudioSystem.Instance.PostEvent(eventName, (Nullable)((AActor)this).D_GetTransform(), (Nullable)null));
			if (num != 0)
			{
				PlayingTagAkEventHandle[tag] = num;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void StopTagAkEvent(FGameplayTag tag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StopTagAkEvent"), StaticClass(), ref num, ref num2))
		{
			StopTagAkEvent_Implementation(tag);
			return;
		}
		__StopTagAkEvent_FunctionParams* ptr = (__StopTagAkEvent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void StopTagAkEvent_Implementation(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags interactionTags = default;
		if (TagsAndCorrespondingEffects.TryGetValue(tag, ref interactionTags))
		{
			StopTagAkEventNoBlueprint(tag, interactionTags);
		}
	}

	private void StopTagAkEventNoBlueprint(FGameplayTag tag, SSceneInteractionTags interactionTags)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (PlayingTagAkEventHandle == null)
		{
			return;
		}
		SSceneInteractionAudio akEvent = interactionTags.AkEvent;
		if (akEvent.AkEvent == null)
		{
			return;
		}
		int value2;
		if (akEvent.AutoMerge)
		{
			if (AkEventPostHandle.TryGetValue(GameplayTagExtensions.TagId(tag), out var value))
			{
				EffectAudioController.Instance.OnStopEffectAudio(value, "SceneInteractionActor.StopTagAkEvent", callback: false);
				AkEventPostHandle.Remove(GameplayTagExtensions.TagId(tag));
			}
		}
		else if (PlayingTagAkEventHandle.TryGetValue(tag, out value2))
		{
			AudioSystem.Instance.ExecuteAction(value2, (EAudioActionType)0, (Nullable)null);
			PlayingTagAkEventHandle.Remove(tag);
		}
	}

	private void PlayStateBasedEffect(SSceneInteractionitem state, EKuroSceneInteractionState targetState)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		TArray<SStateBasedEffect> stateBasedEffect = state.StateBasedEffect;
		for (int i = 0; i < stateBasedEffect.Num(); i++)
		{
			BP_StateMachineEffectBase_C stateBasedEffect2 = TArrayExtensions.GetRef_Unsafe<SStateBasedEffect>(stateBasedEffect, i).StateBasedEffect;
			if (stateBasedEffect2 != null && ((UnrealObject)stateBasedEffect2).IsValid())
			{
				if ((int)targetState == 0)
				{
					stateBasedEffect2.SetState(EEffectState.State1);
				}
				else if ((int)targetState == 1)
				{
					stateBasedEffect2.SetState(EEffectState.State2);
				}
				else if ((int)targetState == 2)
				{
					stateBasedEffect2.SetState(EEffectState.State3);
				}
				else if ((int)targetState == 3)
				{
					stateBasedEffect2.SetState(EEffectState.State4);
				}
				else if ((int)targetState == 4)
				{
					stateBasedEffect2.SetState(EEffectState.State5);
				}
			}
		}
	}

	private void PostStateAkEvent(SSceneInteractionitem state, bool jumpToEnd)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionAudio akEvent = state.AkEvent;
		UAkAudioEvent akEvent2 = akEvent.AkEvent;
		if (akEvent2 == null || (!akEvent2.IsInfinite & jumpToEnd))
		{
			return;
		}
		StopCurrentStateAkEvent("PostStateAkEvent");
		int num;
		if (akEvent.AutoMerge)
		{
			num = EffectAudioController.Instance.AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(((UnrealUObject)akEvent2).GetName()), akEvent.IsFollow ? OneOf<AActor, FTransformDouble>.op_Implicit((AActor)(object)this) : OneOf<AActor, FTransformDouble>.op_Implicit(((AActor)this).D_GetTransform()), null, null, () =>
			{
				CurrentStateAkEventHandle = 0f;
			}, !akEvent.IsFollow);
		}
		else
		{
			string name = ((UnrealUObject)akEvent2).GetName();
			num = (akEvent.IsFollow ? AudioSystem.Instance.PostEvent(name, (AActor)(object)this, (Nullable)null) : AudioSystem.Instance.PostEvent(name, (Nullable)((AActor)this).D_GetTransform(), (Nullable)null));
		}
		if (num != 0)
		{
			MergeCurrentStateAkEvent = akEvent.AutoMerge;
			CurrentStateAkEventHandle = num;
		}
	}

	private void SetStateActorHide(SSceneInteractionitem state)
	{
		TArray<AActor> hideActors = state.HideActors;
		int i = 0;
		for (int num = hideActors.Num(); i < num; i++)
		{
			AActor val = hideActors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(true);
				val.SetActorEnableCollision(false);
			}
			if (!(val is BP_EffectActor_C bP_EffectActor_C))
			{
				continue;
			}
			PendingStateEffects.Remove(bP_EffectActor_C);
			foreach (List<BP_EffectActor_C> value in PendingTagEffects.Values)
			{
				value.Remove(bP_EffectActor_C);
			}
			PendingCrossStateEffects.Remove(bP_EffectActor_C);
		}
	}

	private void SetStateActorShow(SSceneInteractionitem state)
	{
		TArray<AActor> actors = state.Actors;
		if (actors == null)
		{
			return;
		}
		int i = 0;
		for (int num = actors.Num(); i < num; i++)
		{
			AActor val = actors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(false);
				val.SetActorEnableCollision(true);
			}
		}
	}

	private void SetStateActorCollisionProfile(SSceneInteractionitem state, SSceneInteractionitem? lastState)
	{
		if ((UnrealScriptStructProxy)(object)lastState != (UnrealScriptStructProxy)null)
		{
			TMap<AActor, FCollisionProfileName> exitStateActorCollisionProfile = lastState.ExitStateActorCollisionProfile;
			SetActorCollisionProfile(exitStateActorCollisionProfile);
		}
		TMap<AActor, FCollisionProfileName> enterStateActorCollisionProfile = state.EnterStateActorCollisionProfile;
		SetActorCollisionProfile(enterStateActorCollisionProfile);
	}

	public void MakeActorProjection(FTransformDouble transform, ItemMaterialControllerActorData? data = null)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		if (IsProjecting)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)32, "当前已经在投影中，重复调用投影接口", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TArray<AActor> actorsForProjection = ActorsForProjection;
		AActor? projectionRootActor = ProjectionRootActor;
		if (projectionRootActor == null || !((UnrealObject)projectionRootActor).IsValid())
		{
			UWorld? world = GlobalData.World;
			TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(AStaticMeshActor.StaticClass());
			FTransformDouble val2 = ((AActor)this).D_GetTransform();
			ProjectionRootActor = UKuroActorManager.D_SpawnActor((UObject)(object)world, val, ref val2, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, false);
			ProjectionRootActor.RootComponent.SetMobility((EComponentMobility)2);
		}
		if (actorsForProjection.Num() == 0)
		{
			return;
		}
		IsProjecting = true;
		for (int i = 0; i < actorsForProjection.Num(); i++)
		{
			AActor val3 = UKuroStaticLibrary.SpawnActorFromAnother(actorsForProjection.Get(i), (AActor)null);
			if (val3 == null || !((UnrealObject)val3).IsValid())
			{
				continue;
			}
			val3.K2_AttachToActor(ProjectionRootActor, FName.op_Implicit((string)null), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, true, true);
			if (MaterialForProjection != null)
			{
				TArray<AActor> val4 = new TArray<AActor>();
				val3.GetAttachedActors(ref val4, true);
				for (int j = 0; j < val4.Num(); j++)
				{
					TArray<UActorComponent> val5 = val4.Get(j).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
					for (int k = 0; k < val5.Num(); k++)
					{
						UActorComponent val6 = val5.Get(k);
						UStaticMeshComponent val7 = (UStaticMeshComponent)(object)((val6 is UStaticMeshComponent) ? val6 : null);
						int numMaterials = ((UPrimitiveComponent)val7).GetNumMaterials();
						for (int l = 0; l < numMaterials; l++)
						{
							((UPrimitiveComponent)val7).SetMaterial(l, (UMaterialInterface)(object)MaterialForProjection);
						}
					}
				}
				TArray<UActorComponent> val8 = val3.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
				for (int m = 0; m < val8.Num(); m++)
				{
					UActorComponent val9 = val8.Get(m);
					UStaticMeshComponent val10 = (UStaticMeshComponent)(object)((val9 is UStaticMeshComponent) ? val9 : null);
					int numMaterials2 = ((UPrimitiveComponent)val10).GetNumMaterials();
					for (int n = 0; n < numMaterials2; n++)
					{
						((UPrimitiveComponent)val10).SetMaterial(n, (UMaterialInterface)(object)MaterialForProjection);
					}
				}
			}
			if (data != null)
			{
				AddMatrialDataForChildrenActor(val3, data);
			}
		}
		ActorExtensions.D_K2_SetActorTransform(ProjectionRootActor, ref transform, false, (FHitResult)null, false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void UpdateProjectionActorTransform(FTransformDouble transform)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("UpdateProjectionActorTransform"), StaticClass(), ref num, ref num2))
		{
			UpdateProjectionActorTransform_Implementation(transform);
			return;
		}
		__UpdateProjectionActorTransform_FunctionParams* ptr = (__UpdateProjectionActorTransform_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->transform, transform);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void UpdateProjectionActorTransform_Implementation(FTransformDouble transform)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (IsProjecting)
		{
			AActor? projectionRootActor = ProjectionRootActor;
			if (projectionRootActor == null || !((UnrealObject)projectionRootActor).IsValid())
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)32, "找不到投影的Root Actor", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				ActorExtensions.D_K2_SetActorTransform(ProjectionRootActor, ref transform, false, (FHitResult)null, false);
			}
		}
		else
		{
			MakeActorProjection(transform);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AddMatrialDataForChildrenActor(AActor actor, ItemMaterialControllerActorData materialData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddMatrialDataForChildrenActor"), StaticClass(), ref num, ref num2))
		{
			AddMatrialDataForChildrenActor_Implementation(actor, materialData);
			return;
		}
		__AddMatrialDataForChildrenActor_FunctionParams* ptr = (__AddMatrialDataForChildrenActor_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->actor = ((actor != null) ? ((UnrealObject)actor).NativePtr : 0);
		ptr->materialData = ((materialData != null) ? ((UnrealObject)materialData).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddMatrialDataForChildrenActor_Implementation(AActor actor, ItemMaterialControllerActorData materialData)
	{
		if (!((UnrealObject)actor).IsValid())
		{
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i);
			if (((UnrealObject)val2).IsValid())
			{
				ItemMaterialManager.Instance.AddMaterialData(val2, materialData);
			}
		}
		ItemMaterialManager.Instance.AddMaterialData(actor, materialData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveActorProjection()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveActorProjection"), StaticClass(), ref num, ref num2))
		{
			RemoveActorProjection_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemoveActorProjection_Implementation()
	{
		if (IsProjecting)
		{
			AActor? projectionRootActor = ProjectionRootActor;
			if (projectionRootActor == null || !((UnrealObject)projectionRootActor).IsValid())
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)32, "找不到投影的Root Actor", default(ReadOnlySpan<(string, object)>));
				return;
			}
			IsProjecting = false;
			DestroyActor(ProjectionRootActor);
		}
	}

	private void DestroyActor(AActor actor)
	{
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			DestroyActor(val.Get(i));
		}
		if (actor is BP_EffectActor_C bP_EffectActor_C)
		{
			bP_EffectActor_C.StopEffect();
			bP_EffectActor_C.RemoveHandle();
		}
		actor.K2_DestroyActor();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DestroySelf()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DestroySelf"), StaticClass(), ref num, ref num2))
		{
			DestroySelf_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DestroySelf_Implementation()
	{
		UnbindDestructibleDelegates();
		SkeletalMeshDestructibleActorsInternal = null;
		DestroyActor((AActor)(object)this);
	}

	public void SetTagActorHide(SSceneInteractionTags interactionTags)
	{
		TArray<AActor> hideActors = interactionTags.HideActors;
		if (hideActors == null)
		{
			return;
		}
		int i = 0;
		for (int num = hideActors.Num(); i < num; i++)
		{
			AActor val = hideActors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(true);
				val.SetActorEnableCollision(false);
			}
			if (!(val is BP_EffectActor_C bP_EffectActor_C))
			{
				continue;
			}
			if (PendingStateEffects.Contains(bP_EffectActor_C))
			{
				PendingStateEffects.Remove(bP_EffectActor_C);
			}
			foreach (List<BP_EffectActor_C> value in PendingTagEffects.Values)
			{
				if (value.Contains(bP_EffectActor_C))
				{
					value.Remove(bP_EffectActor_C);
				}
			}
			if (PendingCrossStateEffects.ContainsKey(bP_EffectActor_C))
			{
				PendingCrossStateEffects.Remove(bP_EffectActor_C);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ResetTagActorHide(FGameplayTag tag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ResetTagActorHide"), StaticClass(), ref num, ref num2))
		{
			ResetTagActorHide_Implementation(tag);
			return;
		}
		__ResetTagActorHide_FunctionParams* ptr = (__ResetTagActorHide_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ResetTagActorHide_Implementation(FGameplayTag tag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags interactionTags = default;
		if (TagsAndCorrespondingEffects != null && TagsAndCorrespondingEffects.TryGetValue(tag, ref interactionTags))
		{
			ResetTagActorHideNoBlueprint(interactionTags);
		}
	}

	private void ResetTagActorHideNoBlueprint(SSceneInteractionTags interactionTags)
	{
		TArray<AActor> hideActors = interactionTags.HideActors;
		if (hideActors == null)
		{
			return;
		}
		int i = 0;
		for (int num = hideActors.Num(); i < num; i++)
		{
			AActor val = hideActors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(false);
				val.SetActorEnableCollision(true);
			}
		}
	}

	public void SetTagActorShow(SSceneInteractionTags interactionTags)
	{
		TArray<AActor> actors = interactionTags.Actors;
		if (actors == null)
		{
			return;
		}
		int i = 0;
		for (int num = actors.Num(); i < num; i++)
		{
			AActor val = actors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(false);
				val.SetActorEnableCollision(true);
			}
		}
	}

	public void ResetTagActorShow(SSceneInteractionTags interactionTags)
	{
		TArray<AActor> actors = interactionTags.Actors;
		if (actors == null)
		{
			return;
		}
		int i = 0;
		for (int num = actors.Num(); i < num; i++)
		{
			AActor val = actors.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(true);
				val.SetActorEnableCollision(false);
			}
		}
	}

	public void SetTagStaticMehActorCollisionProfile(SSceneInteractionTags interactionTags)
	{
		TMap<AActor, FCollisionProfileName> addTagActorCollisionProfile = interactionTags.AddTagActorCollisionProfile;
		if (addTagActorCollisionProfile != null)
		{
			SetActorCollisionProfile(addTagActorCollisionProfile);
		}
	}

	public void ResetTagStaticMehActorCollisionProfile(SSceneInteractionTags interactionTags)
	{
		TMap<AActor, FCollisionProfileName> removeTagActorCollisionProfile = interactionTags.RemoveTagActorCollisionProfile;
		if (removeTagActorCollisionProfile != null)
		{
			SetActorCollisionProfile(removeTagActorCollisionProfile);
		}
	}

	private void EmitStateReached(Nullable stateKey)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!stateKey.HasValue)
		{
			return;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityById(EntityId);
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				EventSystem.Instance.EmitWithTarget<int, EKuroSceneInteractionState>(entityHandle.Entity, EEventName.OnSceneInteractionStateReached, HandleId, stateKey.Value);
			}
		}
	}

	private void DoSwitchState(bool bWaitForCurrentFinished)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		if (InDoSwitchState)
		{
			return;
		}
		Nullable stateKey = null;
		bool flag = false;
		InDoSwitchState = true;
		try
		{
			if (NextState == null)
			{
				PendingState pendingState = PendingStates.First?.Value;
				if (pendingState == null)
				{
					return;
				}
				PendingStates.RemoveFirst();
				if ((Nullable)pendingState.TargetState == CurrentStateKey)
				{
					return;
				}
				NextState = pendingState;
			}
			PendingState nextState = NextState;
			SSceneInteractionitem valueOrDefault = States.GetValueOrDefault(nextState.TargetState);
			TransitionStateJumpToEnd = nextState.JumpToEnd && !valueOrDefault.NeedExpressionAnyway;
			bool flag2;
			if (bWaitForCurrentFinished)
			{
				flag2 = false;
				ULevelSequencePlayer activeSequencePlayer = ActiveSequencePlayer;
				UMovieSceneSequence obj = ((activeSequencePlayer != null) ? ((UMovieSceneSequencePlayer)activeSequencePlayer).Sequence : null);
				ULevelSequence val = (ULevelSequence)(object)((obj is ULevelSequence) ? obj : null);
				if (activeSequencePlayer != null && val != null && ((UMovieSceneSequencePlayer)activeSequencePlayer).IsPlaying())
				{
					if (((UMovieSceneSequencePlayer)activeSequencePlayer).IsReversed())
					{
						((UMovieSceneSequencePlayer)activeSequencePlayer).PlayReverseLooping(0);
					}
					else
					{
						((UMovieSceneSequencePlayer)activeSequencePlayer).PlayLooping(0);
					}
					flag2 = true;
				}
				if ((UnrealScriptStructProxy)(object)CurrentState != (UnrealScriptStructProxy)null)
				{
					ASkeletalMeshActor? skeletalMesh = CurrentState.AnimMontage.SkeletalMesh;
					USkeletalMeshComponent val2 = ((skeletalMesh != null) ? skeletalMesh.SkeletalMeshComponent : null);
					if (val2 != null)
					{
						UAnimInstance animInstance = val2.GetAnimInstance();
						UAnimMontage montage = CurrentState.AnimMontage.Montage;
						if (montage != null && animInstance != null && animInstance.Montage_IsPlaying(montage))
						{
							UAnimSingleNodeInstance val3 = (UAnimSingleNodeInstance)(object)((animInstance is UAnimSingleNodeInstance) ? animInstance : null);
							if (val3 != null)
							{
								val3.SetLooping(false);
								flag2 = true;
								goto IL_018a;
							}
						}
						if (animInstance is ABP_LevelPrefabDaiyu_C)
						{
							flag2 = true;
						}
					}
				}
				goto IL_018a;
			}
			goto IL_019a;
			IL_019a:
			InWaitingForPlayableFinished = false;
			EKuroSceneInteractionState val4 = nextState.TargetState;
			EKuroSceneInteractionState val5 = default;
			if (nextState.NeedTransition && !InTransition && (UnrealScriptStructProxy)(object)CurrentState != (UnrealScriptStructProxy)null && CurrentState.TransitionMap.TryGetValue(nextState.TargetState, ref val5) && (UnrealScriptStructProxy)(object)States.GetValueOrDefault(val5) != (UnrealScriptStructProxy)null)
			{
				val4 = val5;
			}
			SSceneInteractionitem valueOrDefault2 = States.GetValueOrDefault(val4);
			bool flag3 = val4 != nextState.TargetState;
			if ((UnrealScriptStructProxy)(object)CurrentState != (UnrealScriptStructProxy)null)
			{
				StopState(CurrentState, valueOrDefault2);
				if (NextState != nextState)
				{
					flag = NextState != null;
					return;
				}
			}
			CurrentStateKey = val4;
			PlayState(valueOrDefault2, CurrentState, TransitionStateJumpToEnd, val4);
			if (NextState != nextState)
			{
				flag = NextState != null;
				return;
			}
			InTransition = flag3;
			SwitchingStateRemainTime = (flag3 ? valueOrDefault2.TransitionTime : 0f);
			IsUseTransitionTime = flag3 && !CheckActivePlayable();
			if (!flag3)
			{
				NextState = null;
			}
			stateKey = val4;
			goto end_IL_001a;
			IL_018a:
			if (flag2)
			{
				InWaitingForPlayableFinished = true;
				return;
			}
			goto IL_019a;
			end_IL_001a:;
		}
		finally
		{
			InDoSwitchState = false;
		}
		if (flag)
		{
			DoSwitchState(CurrentState?.WaitForPlayableFinished ?? false);
		}
		else if (stateKey.HasValue)
		{
			EmitStateReached(stateKey);
		}
	}

	public void SetState(EKuroSceneInteractionState state, bool needTransition, bool jumpToEnd)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		if (MaxPendingStateCount == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", LevelName);
			buffer[1] = ("MaxPendingStateCount", MaxPendingStateCount);
			instance.Error((ELogModule)81, (ELogAuthor)40, "场景交互物目标状态队列容量配置不合法", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (States == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", LevelName);
			buffer2[1] = ("HandleID", HandleId);
			instance2.Error((ELogModule)81, (ELogAuthor)40, "状态为Undefined", (ReadOnlySpan<(string, object)>)buffer2);
		}
		SSceneInteractionitem valueOrDefault = States.GetValueOrDefault(state);
		if ((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null)
		{
			if ((int)state != 20)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("未配置状态", (object)(EKuroSceneInteractionState)(byte)(state + 1));
				buffer3[1] = ("Actor", LevelName);
				buffer3[2] = ("HandleID", HandleId);
				instance3.Warn((ELogModule)81, (ELogAuthor)13, "状态未配置", (ReadOnlySpan<(string, object)>)buffer3);
			}
			return;
		}
		int num = PendingStates.Count + ((NextState != null) ? 1 : 0);
		SSceneInteractionitem? currentState = CurrentState;
		bool flag = currentState != null && currentState.WaitForPlayableFinished && InWaitingForPlayableFinished;
		if ((Nullable)state == CurrentStateKey && (num == 0 || valueOrDefault.IsForceSetState))
		{
			return;
		}
		if (valueOrDefault.IsForceSetState)
		{
			if (!flag)
			{
				PendingStates.Clear();
				InTransition = false;
				NextState = new PendingState(state, needTransition, jumpToEnd);
				DoSwitchState(CurrentState?.WaitForPlayableFinished ?? false);
			}
		}
		else if (MaxPendingStateCount > 0 && num >= MaxPendingStateCount)
		{
			if (!flag)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
				buffer4[0] = ("Actor", LevelName);
				buffer4[1] = ("HandleID", HandleId);
				buffer4[2] = ("MaxPendingStateCount", MaxPendingStateCount);
				instance4.Warn((ELogModule)81, (ELogAuthor)13, "场景交互物目标状态队列已满，丢弃新目标", (ReadOnlySpan<(string, object)>)buffer4);
			}
		}
		else
		{
			PendingStates.AddLast(new PendingState(state, needTransition, jumpToEnd));
			if (NextState == null && PendingStates.Count <= 1)
			{
				DoSwitchState(CurrentState?.WaitForPlayableFinished ?? false);
			}
		}
	}

	public void StopState(SSceneInteractionitem stateToStop, SSceneInteractionitem? stateToPlay)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)stateToStop == (UnrealScriptStructProxy)null)
		{
			return;
		}
		RemovePendingStateEffectTick();
		PendingStateEffects.Clear();
		ULevelSequencePlayer? activeSequencePlayer = ActiveSequencePlayer;
		UMovieSceneSequence obj = ((activeSequencePlayer != null) ? ((UMovieSceneSequencePlayer)activeSequencePlayer).Sequence : null);
		ULevelSequence val = (ULevelSequence)(object)((obj is ULevelSequence) ? obj : null);
		if (val != null && val == stateToStop.Sequence.Sequence && stateToStop.Sequence.Sequence != stateToPlay?.Sequence.Sequence)
		{
			StopSequence(val);
		}
		for (int i = 0; i < stateToStop.HideActors.Num(); i++)
		{
			AActor val2 = stateToStop.HideActors.Get(i);
			if (val2 != null)
			{
				val2.SetActorHiddenInGame(false);
				val2.SetActorEnableCollision(true);
			}
		}
		for (int j = 0; j < stateToStop.Effects.Num(); j++)
		{
			stateToStop.Effects.Get(j)?.Stop("[SceneInteractionActor.StopState]", Immediately: false);
		}
		TArray<SSceneInteractionMaterialController> materialControllers = stateToStop.MaterialControllers;
		if (ItemMaterialManager.Instance.AllActorControllerInfoMap != null && materialControllers != null)
		{
			for (int k = 0; k < materialControllers.Num(); k++)
			{
				if (!materialControllers.Get(k).IsRevertMaterial || materialControllers.Get(k).Materials == null)
				{
					continue;
				}
				TArray<AActor> actors = materialControllers.Get(k).Actors;
				for (int l = 0; l < actors.Num(); l++)
				{
					TArray<UActorComponent> val3 = actors.Get(l).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
					for (int m = 0; m < val3.Num(); m++)
					{
						UActorComponent val4 = val3.Get(m);
						UStaticMeshComponent val5 = (UStaticMeshComponent)(object)((val4 is UStaticMeshComponent) ? val4 : null);
						int numMaterials = ((UPrimitiveComponent)val5).GetNumMaterials();
						for (int n = 0; n < numMaterials; n++)
						{
							UMaterialInterface value = null;
							if (RevertMaterialComponentsMaps != null && RevertMaterialComponentsMaps.TryGetValue(val5, out Dictionary<int, UMaterialInterface> value2))
							{
								value2?.TryGetValue(n, out value);
							}
							((UPrimitiveComponent)val5).SetMaterial(n, value);
						}
					}
				}
			}
			if (ItemMaterialManager.Instance.AllActorControllerInfoMap != null)
			{
				for (int num = 0; num < materialControllers.Num(); num++)
				{
					for (int num2 = 0; num2 < materialControllers.Get(num).Actors.Num(); num2++)
					{
						int num3 = (int)stateToStop.MaterialControllers.Get(num).TailIndex - num2;
						if (ItemMaterialManager.Instance.AllActorControllerInfoMap.ContainsKey(num3))
						{
							ItemMaterialManager.Instance.DisableActorData(num3);
						}
					}
				}
			}
		}
		if (CharRenderingComponents != null)
		{
			List<CharRenderingComponent> list = new List<CharRenderingComponent>(CharRenderingComponents.Keys);
			int count = list.Count;
			for (int num4 = 0; num4 < count; num4++)
			{
				if (CharRenderingComponents.TryGetValue(list[num4], out var value3) && value3 != 0 && (TagCharDaHandleList == null || !TagCharDaHandleList.Contains(value3)))
				{
					list[num4].RemoveMaterialControllerDataGroupWithEnding(value3);
				}
			}
		}
		StopCurrentStateAkEvent("停止状态Ak事件");
	}

	public void StopCurrentStateAkEvent(string context)
	{
		_ = CurrentStateAkEventHandle;
		if (MergeCurrentStateAkEvent)
		{
			EffectAudioController.Instance.OnStopEffectAudio((int)CurrentStateAkEventHandle, "SceneInteractionActor." + context, callback: false);
			CurrentStateAkEventHandle = 0f;
		}
		else
		{
			AudioSystem.Instance.ExecuteAction((int)CurrentStateAkEventHandle, (EAudioActionType)0, (Nullable)null);
			CurrentStateAkEventHandle = 0f;
		}
	}

	public void OnAnimPlayEnd(string animName)
	{
		IsAbpAnimPlayEnd = true;
	}

	private bool CheckActivePlayable()
	{
		bool flag = false;
		if (ActiveSequencePlayer != null)
		{
			flag = flag || ((UMovieSceneSequencePlayer)ActiveSequencePlayer).IsPlaying();
		}
		SSceneInteractionMontage sSceneInteractionMontage = CurrentState?.AnimMontage;
		if (sSceneInteractionMontage?.SkeletalMesh != null)
		{
			ASkeletalMeshActor? skeletalMesh = sSceneInteractionMontage.SkeletalMesh;
			USkeletalMeshComponent val = ((skeletalMesh != null) ? skeletalMesh.SkeletalMeshComponent : null);
			if (val != null)
			{
				UAnimInstance animInstance = val.GetAnimInstance();
				if (animInstance != null)
				{
					UAnimMontage montage = sSceneInteractionMontage.Montage;
					if (animInstance is ABP_LevelPrefabDaiyu_C)
					{
						flag = flag || !IsAbpAnimPlayEnd;
					}
					else if (montage != null)
					{
						flag = flag || animInstance.Montage_IsPlaying(montage);
					}
				}
			}
		}
		return flag;
	}

	private bool CheckPlaying(float deltaSeconds, SSceneInteractionitem state)
	{
		if (CheckActivePlayable())
		{
			return true;
		}
		if (!IsUseTransitionTime || SwitchingStateRemainTime == 0f)
		{
			return false;
		}
		SwitchingStateRemainTime -= deltaSeconds;
		return SwitchingStateRemainTime >= 0f;
	}

	private UKuroSceneInteractionActorSystem GetKuroSceneInteractionActorSystem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSceneInteractionActorSystem == null)
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroSceneInteractionActorSystem.StaticClass()));
			KuroSceneInteractionActorSystem = (UKuroSceneInteractionActorSystem?)(object)((subsystem is UKuroSceneInteractionActorSystem) ? subsystem : null);
		}
		return KuroSceneInteractionActorSystem;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual ALevelSequenceActor? GetDirectorBySequence(ULevelSequence sequence)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDirectorBySequence"), StaticClass(), ref num, ref num2))
		{
			return GetDirectorBySequence_Implementation(sequence);
		}
		__GetDirectorBySequence_FunctionParams* ptr = (__GetDirectorBySequence_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->sequence = ((sequence != null) ? ((UnrealObject)sequence).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		ALevelSequenceActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected ALevelSequenceActor? GetDirectorBySequence_Implementation(ULevelSequence sequence)
	{
		if (ActiveSequenceDirectorMap != null && ActiveSequenceDirectorMap.TryGetValue(sequence, out ALevelSequenceActor value))
		{
			return value;
		}
		return null;
	}

	private ALevelSequenceActor? CreateDirectorBySequence(ULevelSequence sequence)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveSequenceDirectorMap == null)
		{
			ActiveSequenceDirectorMap = new Dictionary<ULevelSequence, ALevelSequenceActor>();
		}
		if (GetDirectorBySequence(sequence) != null)
		{
			StopSequence(sequence);
		}
		AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), ((AActor)this).D_GetTransform(), (AActor)null, false);
		ALevelSequenceActor newDirector = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
		ALevelSequenceActor val2 = newDirector;
		ULevelSequencePlayer val3 = ((val2 != null) ? val2.SequencePlayer : null);
		if (val3 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", LevelName);
			buffer[1] = ("HandleID", HandleId);
			instance.Error((ELogModule)81, (ELogAuthor)40, "LevelSequenceActor.SequencePlayer invalid", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		newDirector.bOverrideInstanceData = true;
		UObject defaultInstanceData = newDirector.DefaultInstanceData;
		((UDefaultLevelSequenceInstanceData)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null)).TransformOriginActor = (AActor)(object)this;
		ActiveSequenceDirectorMap[sequence] = newDirector;
		Action sendPlaySequenceEvent = () =>
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
			if (entityByPbDataId != null)
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true && newDirector.SequencePlayer != null)
				{
					EventSystem.Instance.EmitWithTarget<int, UMovieSceneSequencePlayer>(entityByPbDataId.Entity, EEventName.OnSceneInteractionSequencePlay, HandleId, (UMovieSceneSequencePlayer)(object)newDirector.SequencePlayer);
				}
			}
		};
		Action removeDirector = null;
		TTimerAction val5 = default;
		removeDirector = () =>
		{
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Expected Obj, but got Unknown
			//IL_0174: Expected Obj, but got Unknown
			ULevelSequencePlayer sequencePlayer = newDirector.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).OnStop.Remove(removeDirector);
				((UMovieSceneSequencePlayer)sequencePlayer).OnFinished.Remove(removeDirector);
				((UMovieSceneSequencePlayer)sequencePlayer).OnPlay.Remove(sendPlaySequenceEvent);
				((UMovieSceneSequencePlayer)sequencePlayer).OnPlayReverse.Remove(sendPlaySequenceEvent);
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
				if (entityByPbDataId != null)
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
					{
						EventSystem.Instance.EmitWithTarget<int, UMovieSceneSequencePlayer>(entityByPbDataId.Entity, EEventName.OnSceneInteractionSequenceOver, HandleId, (UMovieSceneSequencePlayer)(object)sequencePlayer);
					}
				}
				MechanismTimelineModel.Instance.UnRegisterSequenceContext((UMovieSceneSequencePlayer)(object)sequencePlayer);
			}
			if (ActiveSequenceDirectorMap != null && ActiveSequenceDirectorMap.TryGetValue(sequence, out ALevelSequenceActor value) && value == newDirector)
			{
				ActiveSequenceDirectorMap.Remove(sequence);
			}
			DirectorConfigMap?.Remove(newDirector);
			if (ActiveSequencePlayer == sequencePlayer)
			{
				ActiveSequencePlayer = null;
			}
			if (((UnrealObject)newDirector).IsValid())
			{
				TimerSystemInstance instance2 = TimerSystem.Instance;
				TTimerAction val4 = val5;
				if (val4 == null)
				{
					val5 = (float _) =>
					{
						ActorSystem.Instance.Put("SceneInteractionActor.CreateDirectorBySequence", (AActor)(object)newDirector, (TClearFunction)null);
					};
					TTimerAction val6 = val5;
					val5 = val5;
					val4 = val6;
				}
				instance2.Next(val4, (Stat)null, (string)null);
			}
		};
		((UMovieSceneSequencePlayer)val3).OnPlay.Add(sendPlaySequenceEvent);
		((UMovieSceneSequencePlayer)val3).OnPlayReverse.Add(sendPlaySequenceEvent);
		((UMovieSceneSequencePlayer)val3).OnStop.Add(removeDirector);
		((UMovieSceneSequencePlayer)val3).OnFinished.Add(removeDirector);
		return newDirector;
	}

	public void PlayExtraEffectOnTagsChange(FGameplayTag tag, bool jumpToEnd = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects != null && TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags))
		{
			PlayTagEffect(tag, sSceneInteractionTags);
			PlayTagCharMaterialControllerNew(sSceneInteractionTags);
			PlayTagMaterialController(sSceneInteractionTags);
			TagsAndCorrespondingEffects[tag] = sSceneInteractionTags;
			PostTagAkEvent(tag, sSceneInteractionTags, jumpToEnd);
			SetTagActorShow(sSceneInteractionTags);
			SetTagActorHide(sSceneInteractionTags);
			PlayTagSequence(sSceneInteractionTags, jumpToEnd);
			PlayTagSkeletalMeshDestruction(sSceneInteractionTags, jumpToEnd);
			SetTagStaticMehActorCollisionProfile(sSceneInteractionTags);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void StopExtraEffectOnTagsChange(FGameplayTag tag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StopExtraEffectOnTagsChange"), StaticClass(), ref num, ref num2))
		{
			StopExtraEffectOnTagsChange_Implementation(tag);
			return;
		}
		__StopExtraEffectOnTagsChange_FunctionParams* ptr = (__StopExtraEffectOnTagsChange_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void StopExtraEffectOnTagsChange_Implementation(FGameplayTag tag)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (TagsAndCorrespondingEffects != null)
		{
			SSceneInteractionTags sSceneInteractionTags = default;
			TagsAndCorrespondingEffects.TryGetValue(tag, ref sSceneInteractionTags);
			StopTagEffect(tag, sSceneInteractionTags);
			if (!((UnrealScriptStructProxy)(object)sSceneInteractionTags == (UnrealScriptStructProxy)null))
			{
				StopTagMaterialController(sSceneInteractionTags);
				StopTagAkEventNoBlueprint(tag, sSceneInteractionTags);
				ResetTagActorShow(sSceneInteractionTags);
				ResetTagActorHideNoBlueprint(sSceneInteractionTags);
				StopTagSequence(sSceneInteractionTags);
				ResetTagStaticMehActorCollisionProfile(sSceneInteractionTags);
			}
		}
	}

	public void UpdateHitInfo(FVectorDouble pos, FVector dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		HitLocation = pos;
		HitDirection.Set((double)dir.X, (double)dir.Y, (double)dir.Z);
	}

	public void UpdateRangeOverlapInfo(bool isEnter, AActor otherActor)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (!isEnter)
		{
			RangeOtherActorLocation = null;
			RangeOtherActorVelocityProxy = null;
		}
		else
		{
			if (otherActor == null || !((UnrealObject)otherActor).IsValid())
			{
				return;
			}
			RangeOtherActorLocation = otherActor.D_K2_GetActorLocation();
			EntityHandle entityByActor = ActorUtils.GetEntityByActor(otherActor, showLog: false);
			if (entityByActor != null)
			{
				switch (RangeOtherActorVelocitySource)
				{
				case BPELevelPrefabDestructibleOverlapSource.角色:
				{
					WorldEntity? entity2 = entityByActor.Entity;
					CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
					if (characterActorComponent != null)
					{
						RangeOtherActorVelocityProxy = characterActorComponent.ActorVelocityProxy;
					}
					break;
				}
				case BPELevelPrefabDestructibleOverlapSource.载具:
				{
					WorldEntity? entity = entityByActor.Entity;
					VehicleActorComponent vehicleActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<VehicleActorComponent>() : null);
					if (vehicleActorComponent != null)
					{
						RangeOtherActorVelocityProxy = vehicleActorComponent.ActorVelocityProxy;
					}
					break;
				}
				}
			}
			else
			{
				UActorComponent componentByClass = otherActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCharacterMovementComponent.StaticClass()));
				UCharacterMovementComponent val = (UCharacterMovementComponent)(object)((componentByClass is UCharacterMovementComponent) ? componentByClass : null);
				if (val != null)
				{
					RangeOtherActorVelocityProxy = Vector.Create((IVector)(object)((UMovementComponent)val).Velocity);
				}
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void TryStopCurrentState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TryStopCurrentState"), StaticClass(), ref num, ref num2))
		{
			TryStopCurrentState_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void TryStopCurrentState_Implementation()
	{
		if ((UnrealScriptStructProxy)(object)CurrentState != (UnrealScriptStructProxy)null)
		{
			StopState(CurrentState, null);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 使用字段值切换状态()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("使用字段值切换状态"), StaticClass(), ref num, ref num2))
		{
			使用字段值切换状态_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 使用字段值切换状态_Implementation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ChangeStateInternal(模拟状态);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState1()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState1"), StaticClass(), ref num, ref num2))
		{
			ChangeState1_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState1_Implementation()
	{
		MechanismUtils.GetAllAnimNotifyEventsByPath("/Game/Aki/GamePlay/Mechanism/Test.Test", (List<IEventData>? eventData) =>
		{
			if (eventData != null)
			{
				foreach (IEventData eventDatum in eventData)
				{
					_ = eventDatum;
				}
			}
		});
		MechanismUtils.GetAllAnimNotifyStateEventsByPath("/Game/Aki/GamePlay/Mechanism/Test.Test", (List<IEventData>? eventData) =>
		{
			if (eventData != null)
			{
				foreach (IEventData eventDatum2 in eventData)
				{
					_ = eventDatum2;
				}
			}
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState2()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState2"), StaticClass(), ref num, ref num2))
		{
			ChangeState2_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState2_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState3()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState3"), StaticClass(), ref num, ref num2))
		{
			ChangeState3_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState3_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState4()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState4"), StaticClass(), ref num, ref num2))
		{
			ChangeState4_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState4_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)3);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState5()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState5"), StaticClass(), ref num, ref num2))
		{
			ChangeState5_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState5_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)4);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState6()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState6"), StaticClass(), ref num, ref num2))
		{
			ChangeState6_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState6_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)5);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState7()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState7"), StaticClass(), ref num, ref num2))
		{
			ChangeState7_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState7_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)6);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState8()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState8"), StaticClass(), ref num, ref num2))
		{
			ChangeState8_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState8_Implementation()
	{
		ChangeStateInternal((EKuroSceneInteractionState)7);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 模拟Tag添加()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("模拟Tag添加"), StaticClass(), ref num, ref num2))
		{
			模拟Tag添加_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 模拟Tag添加_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_ = 模拟Tag;
		PlayExtraEffectOnTagsChange(模拟Tag, 跳过表现过程);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 模拟Tag移除()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("模拟Tag移除"), StaticClass(), ref num, ref num2))
		{
			模拟Tag移除_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 模拟Tag移除_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		_ = 模拟Tag;
		StopExtraEffectOnTagsChange(模拟Tag);
		SSceneInteractionTags sSceneInteractionTags = default;
		if (TagsAndCorrespondingEffects == null || !TagsAndCorrespondingEffects.TryGetValue(模拟Tag, ref sSceneInteractionTags))
		{
			return;
		}
		SSceneInteractionSequence sSceneInteractionSequence = sSceneInteractionTags?.Sequence;
		if (!((UnrealScriptStructProxy)(object)sSceneInteractionSequence != (UnrealScriptStructProxy)null))
		{
			return;
		}
		SSceneInteractionSequence sSceneInteractionSequence2 = new SSceneInteractionSequence
		{
			Sequence = sSceneInteractionSequence.Sequence,
			IsLoop = sSceneInteractionSequence.IsLoop,
			Reverse = !sSceneInteractionSequence.Reverse,
			PlayRate = sSceneInteractionSequence.PlayRate
		};
		ULevelSequence sequence = sSceneInteractionSequence2.Sequence;
		if (sequence != null)
		{
			ALevelSequenceActor val = CreateDirectorBySequence(sequence);
			if (val != null)
			{
				PlaySequence(val, sSceneInteractionSequence2, sSceneInteractionTags.Actors, jumpToEnd: true);
			}
		}
	}

	private void ChangeStateInternal(EKuroSceneInteractionState stateId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)103, (ELogAuthor)19, "change state", new ReadOnlySpan<(string, object)>(("stateId", (object)stateId)));
		Active = true;
		SetState(stateId, 需要过渡状态, 跳过表现过程);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 重置()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("重置"), StaticClass(), ref num, ref num2))
		{
			重置_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 重置_Implementation()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		string[] array = UKismetSystemLibrary.GetPathName((UObject)(object)((AActor)this).GetLevel()).Split('/');
		string text = "";
		for (int i = 1; i < array.Length - 1; i++)
		{
			string text2 = array[i];
			text = text + "/" + text2;
		}
		string text3 = array[^1].Split(':')[0].Split('.')[^1];
		text = text + "/" + text3;
		Log.Instance.Info((ELogModule)103, (ELogAuthor)19, "ResetState", new ReadOnlySpan<(string, object)>(("levelName", (object)text)));
		TsCharacterController? characterController = Global.CharacterController;
		if (characterController != null)
		{
			((APlayerController)characterController).ClientTravel(text, (ETravelType)0, true, default(FGuid));
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionActor.SceneInteractionActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SceneInteractionActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SceneInteractionActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SceneInteractionActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
	}

	protected unsafe virtual void __CPPCALL_SetOverrideSeqBindActor_Implementation(__SetOverrideSeqBindActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actorToBind);
		string bindingName = FString.ToString((void*)(&__Params->bindingName));
		SetOverrideSeqBindActor_Implementation(orCreateUObjectByNativePointer, bindingName);
	}

	protected unsafe virtual void __CPPCALL_UnsetOverrideSeqBindActor_Implementation(__UnsetOverrideSeqBindActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actorToUnbind);
		string bindingName = FString.ToString((void*)(&__Params->bindingName));
		UnsetOverrideSeqBindActor_Implementation(orCreateUObjectByNativePointer, bindingName);
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected virtual void __CPPCALL_AddNewState_Implementation()
	{
		AddNewState_Implementation();
	}

	protected virtual void __CPPCALL_AddNewEffect_Implementation()
	{
		AddNewEffect_Implementation();
	}

	protected virtual void __CPPCALL_AddNewEndEffect_Implementation()
	{
		AddNewEndEffect_Implementation();
	}

	protected virtual void __CPPCALL_UpdateTimeDilation_Implementation()
	{
		UpdateTimeDilation_Implementation();
	}

	protected unsafe virtual void __CPPCALL_CheckAllEffectPlaying_Implementation(__CheckAllEffectPlaying_FunctionParams* __Params)
	{
		__Params->__Result = CheckAllEffectPlaying_Implementation();
	}

	protected unsafe virtual void __CPPCALL_PlayKuroSkeletalMeshDestruction_Implementation(__PlayKuroSkeletalMeshDestruction_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		PlayKuroSkeletalMeshDestruction_Implementation(orCreateUObjectByNativePointer, __Params->isJumpToEnd);
	}

	protected unsafe virtual void __CPPCALL_OverrideKuroDestructibleActorPhysicsVelocity_Implementation(__OverrideKuroDestructibleActorPhysicsVelocity_FunctionParams* __Params)
	{
		AKuroDestructibleActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroDestructibleActor>(__Params->skeletalMeshDestruction);
		OverrideKuroDestructibleActorPhysicsVelocity_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_GetActiveSequenceRemainTime_Implementation(__GetActiveSequenceRemainTime_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->sequence);
		__Params->__Result = GetActiveSequenceRemainTime_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_ApplyAnimOptimizationParams_Implementation(__ApplyAnimOptimizationParams_FunctionParams* __Params)
	{
		ApplyAnimOptimizationParams_Implementation(__Params->bUseDistanceMap);
	}

	protected virtual void __CPPCALL_PendingPlayStateEffect_Implementation()
	{
		PendingPlayStateEffect_Implementation();
	}

	protected virtual void __CPPCALL_RemovePendingStateEffectTick_Implementation()
	{
		RemovePendingStateEffectTick_Implementation();
	}

	protected virtual void __CPPCALL_PendingPlayCrossStateEffect_Implementation()
	{
		PendingPlayCrossStateEffect_Implementation();
	}

	protected virtual void __CPPCALL_RemovePendingCrossStateEffectTick_Implementation()
	{
		RemovePendingCrossStateEffectTick_Implementation();
	}

	protected virtual void __CPPCALL_PendingPlayTagEffect_Implementation()
	{
		PendingPlayTagEffect_Implementation();
	}

	protected virtual void __CPPCALL_RemovePendingTagEffectTick_Implementation()
	{
		RemovePendingTagEffectTick_Implementation();
	}

	protected unsafe virtual void __CPPCALL_PostAutoMergeEvent_Implementation(__PostAutoMergeEvent_FunctionParams* __Params)
	{
		string eventName = FString.ToString((void*)(&__Params->eventName));
		PostAutoMergeEvent_Implementation(eventName, __Params->tagId, __Params->follow);
	}

	protected unsafe virtual void __CPPCALL_PostTagEvent_Implementation(__PostTagEvent_FunctionParams* __Params)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		string eventName = FString.ToString((void*)(&__Params->eventName));
		PostTagEvent_Implementation(eventName, __Params->tag, __Params->follow);
	}

	protected unsafe virtual void __CPPCALL_StopTagAkEvent_Implementation(__StopTagAkEvent_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		StopTagAkEvent_Implementation(__Params->tag);
	}

	protected unsafe virtual void __CPPCALL_UpdateProjectionActorTransform_Implementation(__UpdateProjectionActorTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateProjectionActorTransform_Implementation(__Params->transform);
	}

	protected unsafe virtual void __CPPCALL_AddMatrialDataForChildrenActor_Implementation(__AddMatrialDataForChildrenActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		ItemMaterialControllerActorData orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ItemMaterialControllerActorData>(__Params->materialData);
		AddMatrialDataForChildrenActor_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected virtual void __CPPCALL_RemoveActorProjection_Implementation()
	{
		RemoveActorProjection_Implementation();
	}

	protected virtual void __CPPCALL_DestroySelf_Implementation()
	{
		DestroySelf_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ResetTagActorHide_Implementation(__ResetTagActorHide_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ResetTagActorHide_Implementation(__Params->tag);
	}

	protected unsafe virtual void __CPPCALL_GetDirectorBySequence_Implementation(__GetDirectorBySequence_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->sequence);
		nint* num = &__Params->__Result;
		ALevelSequenceActor? directorBySequence_Implementation = GetDirectorBySequence_Implementation(orCreateUObjectByNativePointer);
		*num = ((directorBySequence_Implementation != null) ? ((UnrealObject)directorBySequence_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_StopExtraEffectOnTagsChange_Implementation(__StopExtraEffectOnTagsChange_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		StopExtraEffectOnTagsChange_Implementation(__Params->tag);
	}

	protected virtual void __CPPCALL_TryStopCurrentState_Implementation()
	{
		TryStopCurrentState_Implementation();
	}

	protected virtual void __CPPCALL_使用字段值切换状态_Implementation()
	{
		使用字段值切换状态_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState1_Implementation()
	{
		ChangeState1_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState2_Implementation()
	{
		ChangeState2_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState3_Implementation()
	{
		ChangeState3_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState4_Implementation()
	{
		ChangeState4_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState5_Implementation()
	{
		ChangeState5_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState6_Implementation()
	{
		ChangeState6_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState7_Implementation()
	{
		ChangeState7_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState8_Implementation()
	{
		ChangeState8_Implementation();
	}

	protected virtual void __CPPCALL_模拟Tag添加_Implementation()
	{
		模拟Tag添加_Implementation();
	}

	protected virtual void __CPPCALL_模拟Tag移除_Implementation()
	{
		模拟Tag移除_Implementation();
	}

	protected virtual void __CPPCALL_重置_Implementation()
	{
		重置_Implementation();
	}
}
