using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionTags.SSceneInteractionTags")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionTags : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionTags.SSceneInteractionTags";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Effects;

	private TArray<BP_EffectActor_C>? _Effects;

	internal static int __PropertyOffset_Actors;

	private TArray<AActor>? _Actors;

	internal static int __PropertyOffset_HideActors;

	private TArray<AActor>? _HideActors;

	internal static int __PropertyOffset_MaterialControllers;

	private TArray<SSceneInteractionMaterialController>? _MaterialControllers;

	internal static int __PropertyOffset_SpecilEffects;

	private TArray<BP_EffectActor_C>? _SpecilEffects;

	internal static int __PropertyOffset_Sequence;

	private SSceneInteractionSequence? _Sequence;

	internal static int __PropertyOffset_EndEffects;

	private TArray<BP_EffectActor_C>? _EndEffects;

	internal static int __PropertyOffset_AkEvent;

	private SSceneInteractionAudio? _AkEvent;

	internal static int __PropertyOffset_SkeletalMeshDestructibleActors;

	private TArray<AKuroDestructibleActor>? _SkeletalMeshDestructibleActors;

	internal static int __PropertyOffset_HitInfo;

	private SSceneInteractionDestructibleInfo? _HitInfo;

	internal static int __PropertyOffset_AddTagActorCollisionProfile;

	private TMap<AActor, FCollisionProfileName>? _AddTagActorCollisionProfile;

	internal static int __PropertyOffset_RemoveTagActorCollisionProfile;

	private TMap<AActor, FCollisionProfileName>? _RemoveTagActorCollisionProfile;

	internal static int __PropertyOffset_CharacterDataGroupForOrgan;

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

	public TArray<BP_EffectActor_C> SpecilEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecilEffects ?? (_SpecilEffects = new TArray<BP_EffectActor_C>(((UnrealObject)this).NativePtr + __PropertyOffset_SpecilEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_EffectActor_C>(SpecilEffects, value);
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

	public TArray<BP_EffectActor_C> EndEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EndEffects ?? (_EndEffects = new TArray<BP_EffectActor_C>(((UnrealObject)this).NativePtr + __PropertyOffset_EndEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_EffectActor_C>(EndEffects, value);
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

	public TArray<AKuroDestructibleActor> SkeletalMeshDestructibleActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkeletalMeshDestructibleActors ?? (_SkeletalMeshDestructibleActors = new TArray<AKuroDestructibleActor>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshDestructibleActors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AKuroDestructibleActor>(SkeletalMeshDestructibleActors, value);
		}
	}

	public SSceneInteractionDestructibleInfo HitInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HitInfo ?? (_HitInfo = new SSceneInteractionDestructibleInfo(((UnrealObject)this).NativePtr + __PropertyOffset_HitInfo, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionDestructibleInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HitInfo, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<AActor, FCollisionProfileName> AddTagActorCollisionProfile
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTagActorCollisionProfile ?? (_AddTagActorCollisionProfile = new TMap<AActor, FCollisionProfileName>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTagActorCollisionProfile, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<AActor, FCollisionProfileName>(AddTagActorCollisionProfile, value);
		}
	}

	public TMap<AActor, FCollisionProfileName> RemoveTagActorCollisionProfile
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RemoveTagActorCollisionProfile ?? (_RemoveTagActorCollisionProfile = new TMap<AActor, FCollisionProfileName>(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveTagActorCollisionProfile, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<AActor, FCollisionProfileName>(RemoveTagActorCollisionProfile, value);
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionTags.SSceneInteractionTags", ref _ScriptStructPtr));
	}

	public SSceneInteractionTags()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionTags(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionTags(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionTags(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionTags(Pointer, MemoryOwner);
	}
}
