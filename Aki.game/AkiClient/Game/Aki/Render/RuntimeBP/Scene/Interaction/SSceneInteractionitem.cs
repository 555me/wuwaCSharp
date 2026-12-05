using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionitem.SSceneInteractionitem")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionitem : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionitem.SSceneInteractionitem";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Sequence;

	private SSceneInteractionSequence? _Sequence;

	internal static int __PropertyOffset_AnimMontage;

	private SSceneInteractionMontage? _AnimMontage;

	internal static int __PropertyOffset_Effects;

	private TArray<BP_EffectActor_C>? _Effects;

	internal static int __PropertyOffset_Actors;

	private TArray<AActor>? _Actors;

	internal static int __PropertyOffset_HideActors;

	private TArray<AActor>? _HideActors;

	internal static int __PropertyOffset_TransitionMap;

	private TMap<EKuroSceneInteractionState, EKuroSceneInteractionState>? _TransitionMap;

	internal static int __PropertyOffset_MaterialControllers;

	private TArray<SSceneInteractionMaterialController>? _MaterialControllers;

	internal static int __PropertyOffset_AkEvent;

	private SSceneInteractionAudio? _AkEvent;

	internal static int __PropertyOffset_StateBasedEffect;

	private TArray<SStateBasedEffect>? _StateBasedEffect;

	internal static int __PropertyOffset_IsForceSetState;

	internal static int __PropertyOffset_CharacterDataGroupForOrgan;

	internal static int __PropertyOffset_CrossStateEffects;

	private TArray<SSceneInteractionCrossStateEffect>? _CrossStateEffects;

	internal static int __PropertyOffset_TransitionTime;

	internal static int __PropertyOffset_NeedExpressionAnyway;

	internal static int __PropertyOffset_BP_MaterialRuntimeParUpdate;

	internal static int __PropertyOffset_SkeletalMeshDestructible;

	private SSceneInteractionActorSkeletalMeshDestructible? _SkeletalMeshDestructible;

	internal static int __PropertyOffset_EnterStateActorCollisionProfile;

	private TMap<AActor, FCollisionProfileName>? _EnterStateActorCollisionProfile;

	internal static int __PropertyOffset_ExitStateActorCollisionProfile;

	private TMap<AActor, FCollisionProfileName>? _ExitStateActorCollisionProfile;

	internal static int __PropertyOffset_WaitForPlayableFinished;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public SSceneInteractionSequence Sequence
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Sequence ?? (_Sequence = new SSceneInteractionSequence(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionSequence.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Sequence, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SSceneInteractionMontage AnimMontage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AnimMontage ?? (_AnimMontage = new SSceneInteractionMontage(((UnrealObject)this).NativePtr + __PropertyOffset_AnimMontage, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionMontage.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AnimMontage, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<BP_EffectActor_C> Effects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Effects ?? (_Effects = new TArray<BP_EffectActor_C>(((UnrealObject)this).NativePtr + __PropertyOffset_Effects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_EffectActor_C>(Effects, value);
		}
	}

	public TArray<AActor> Actors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Actors ?? (_Actors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_Actors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(Actors, value);
		}
	}

	public TArray<AActor> HideActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HideActors ?? (_HideActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_HideActors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(HideActors, value);
		}
	}

	public TMap<EKuroSceneInteractionState, EKuroSceneInteractionState> TransitionMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TransitionMap ?? (_TransitionMap = new TMap<EKuroSceneInteractionState, EKuroSceneInteractionState>(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<EKuroSceneInteractionState, EKuroSceneInteractionState>(TransitionMap, value);
		}
	}

	public TArray<SSceneInteractionMaterialController> MaterialControllers
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaterialControllers ?? (_MaterialControllers = new TArray<SSceneInteractionMaterialController>(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialControllers, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSceneInteractionMaterialController>(MaterialControllers, value);
		}
	}

	public SSceneInteractionAudio AkEvent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AkEvent ?? (_AkEvent = new SSceneInteractionAudio(((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionAudio.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SStateBasedEffect> StateBasedEffect
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StateBasedEffect ?? (_StateBasedEffect = new TArray<SStateBasedEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_StateBasedEffect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SStateBasedEffect>(StateBasedEffect, value);
		}
	}

	public unsafe bool IsForceSetState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceSetState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceSetState) = value;
		}
	}

	public unsafe PD_CharacterControllerDataGroup_C? CharacterDataGroupForOrgan
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerDataGroup_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDataGroupForOrgan));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDataGroupForOrgan), (IUnrealUObject)(object)value);
		}
	}

	public TArray<SSceneInteractionCrossStateEffect> CrossStateEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CrossStateEffects ?? (_CrossStateEffects = new TArray<SSceneInteractionCrossStateEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_CrossStateEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSceneInteractionCrossStateEffect>(CrossStateEffects, value);
		}
	}

	public unsafe float TransitionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTime) = value;
		}
	}

	public unsafe bool NeedExpressionAnyway
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedExpressionAnyway);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedExpressionAnyway) = value;
		}
	}

	public unsafe BP_MaterialRuntimeParUpdate_C? BP_MaterialRuntimeParUpdate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_MaterialRuntimeParUpdate_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_MaterialRuntimeParUpdate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_MaterialRuntimeParUpdate), (IUnrealUObject)(object)value);
		}
	}

	public SSceneInteractionActorSkeletalMeshDestructible SkeletalMeshDestructible
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkeletalMeshDestructible ?? (_SkeletalMeshDestructible = new SSceneInteractionActorSkeletalMeshDestructible(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshDestructible, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionActorSkeletalMeshDestructible.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshDestructible, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<AActor, FCollisionProfileName> EnterStateActorCollisionProfile
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EnterStateActorCollisionProfile ?? (_EnterStateActorCollisionProfile = new TMap<AActor, FCollisionProfileName>(((UnrealObject)this).NativePtr + __PropertyOffset_EnterStateActorCollisionProfile, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<AActor, FCollisionProfileName>(EnterStateActorCollisionProfile, value);
		}
	}

	public TMap<AActor, FCollisionProfileName> ExitStateActorCollisionProfile
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExitStateActorCollisionProfile ?? (_ExitStateActorCollisionProfile = new TMap<AActor, FCollisionProfileName>(((UnrealObject)this).NativePtr + __PropertyOffset_ExitStateActorCollisionProfile, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<AActor, FCollisionProfileName>(ExitStateActorCollisionProfile, value);
		}
	}

	public unsafe bool WaitForPlayableFinished
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitForPlayableFinished);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitForPlayableFinished) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionitem.SSceneInteractionitem", ref _ScriptStructPtr));
	}

	public SSceneInteractionitem()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionitem(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionitem(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionitem(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionitem(Pointer, MemoryOwner);
	}
}
