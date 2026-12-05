using System;
using System.Collections.Generic;
using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateMeshVisible : AiStateMachineState
{
	public Nullable Tag;

	public bool Visible;

	public bool PropagateToChildren;

	public List<USkeletalMeshComponent>? MeshComponentsCache;

	public AiStateMachineStateMeshVisible(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tag = new FName(state.BindMeshVisible.Tag);
		Visible = state.BindMeshVisible.Visible;
		PropagateToChildren = state.BindMeshVisible.PropagateToChildren;
		return true;
	}

	private void InitMeshComponentsCache()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (MeshComponentsCache != null)
		{
			return;
		}
		TArray<UActorComponent> componentsByTag = ((AActor)Node.ActorComponent.Actor).GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), Tag.Value);
		MeshComponentsCache = new List<USkeletalMeshComponent>();
		Enumerator<UActorComponent> enumerator = componentsByTag.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				MeshComponentsCache.Add((USkeletalMeshComponent)(object)((current is USkeletalMeshComponent) ? current : null));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		InitMeshComponentsCache();
		if (MeshComponentsCache == null)
		{
			return;
		}
		foreach (USkeletalMeshComponent item in MeshComponentsCache)
		{
			((USceneComponent)item).SetHiddenInGame(!Visible, PropagateToChildren);
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		if (Node.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return;
		}
		InitMeshComponentsCache();
		if (MeshComponentsCache == null)
		{
			return;
		}
		foreach (USkeletalMeshComponent item in MeshComponentsCache)
		{
			((USceneComponent)item).SetHiddenInGame(Visible, PropagateToChildren);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
