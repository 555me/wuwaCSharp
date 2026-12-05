using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionActorSkeletalmeshDestructible.SSceneInteractionActorSkeletalMeshDestructible")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionActorSkeletalMeshDestructible : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionActorSkeletalmeshDestructible.SSceneInteractionActorSkeletalMeshDestructible";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PlayDestructionAllImmediately;

	private TArray<AKuroDestructibleActor>? _PlayDestructionAllImmediately;

	internal static int __PropertyOffset_CanPlayDestructionWhenHit;

	private TArray<AKuroDestructibleActor>? _CanPlayDestructionWhenHit;

	internal static int __PropertyOffset_HitInfo;

	private SSceneInteractionDestructibleInfo? _HitInfo;

	public TArray<AKuroDestructibleActor> PlayDestructionAllImmediately
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PlayDestructionAllImmediately ?? (_PlayDestructionAllImmediately = new TArray<AKuroDestructibleActor>(((UnrealObject)this).NativePtr + __PropertyOffset_PlayDestructionAllImmediately, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AKuroDestructibleActor>(PlayDestructionAllImmediately, value);
		}
	}

	public TArray<AKuroDestructibleActor> CanPlayDestructionWhenHit
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CanPlayDestructionWhenHit ?? (_CanPlayDestructionWhenHit = new TArray<AKuroDestructibleActor>(((UnrealObject)this).NativePtr + __PropertyOffset_CanPlayDestructionWhenHit, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AKuroDestructibleActor>(CanPlayDestructionWhenHit, value);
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionActorSkeletalmeshDestructible.SSceneInteractionActorSkeletalMeshDestructible", ref _ScriptStructPtr));
	}

	public SSceneInteractionActorSkeletalMeshDestructible()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionActorSkeletalMeshDestructible(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionActorSkeletalMeshDestructible(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionActorSkeletalMeshDestructible(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionActorSkeletalMeshDestructible(Pointer, MemoryOwner);
	}
}
