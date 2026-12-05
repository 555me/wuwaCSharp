using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

public class NpcPerformInteractState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null) : NpcPerformBaseState(owner, state, stateMachine)
{
	private string InteractMontage = "";

	private UAnimMontage? MontagePlaying;

	private bool HaveInteractConfig;

	private IEnumerable<IConditionalNpcPerformOnInteract>? ConditionalInteractConfig;

	private string ConditionalInteractMontage = "";

	private bool NotInterrupMontageOnExit;

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (HaveInteractConfig && fromState == ENpcPerformState.Idle)
		{
			return !component.IsInPlot;
		}
		return false;
	}

	protected override void OnCreate(IEntityArgs? args = null)
	{
		base.OnCreate(args);
		NpcPerformComponent p = args.GetP1<NpcPerformComponent>();
		object value;
		if (p == null)
		{
			value = null;
		}
		else
		{
			INpcPerformOnInteract showOnInteract = p.ShowOnInteract;
			value = ((showOnInteract != null) ? showOnInteract.Montage : null);
		}
		if (string.IsNullOrEmpty((string?)value) && ((p != null) ? p.ConditionalShowOnInteracts : null) == null)
		{
			HaveInteractConfig = false;
			return;
		}
		HaveInteractConfig = true;
		object value2;
		if (p == null)
		{
			value2 = null;
		}
		else
		{
			INpcPerformOnInteract showOnInteract2 = p.ShowOnInteract;
			value2 = ((showOnInteract2 != null) ? showOnInteract2.Montage : null);
		}
		if (!string.IsNullOrEmpty((string?)value2))
		{
			InteractMontage = p.ShowOnInteract.Montage;
		}
		else if (((p != null) ? p.ConditionalShowOnInteracts : null) != null)
		{
			ConditionalInteractConfig = p.ConditionalShowOnInteracts;
		}
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		if (!string.IsNullOrEmpty(InteractMontage))
		{
			ResourceSystem.Instance.LoadAsync<UAnimMontage>(InteractMontage, (Action<UAnimMontage, string>)((UAnimMontage? asset, string path) =>
			{
				if (asset != null && ((UnrealObject)asset).IsValid())
				{
					EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
					if (owner != null && owner.Valid)
					{
						PlayMontage(new IPlayMontageParam
						{
							MontageAsset = asset
						});
						MontagePlaying = asset;
					}
				}
			}), 100, "js_undefined");
		}
		EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnInteractPlotEnd, OnInteractPlotEnd);
		ConditionalInteractMontage = "";
		NotInterrupMontageOnExit = false;
		if (ConditionalInteractConfig == null)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterActorComponent>();
		foreach (IConditionalNpcPerformOnInteract item in ConditionalInteractConfig)
		{
			if (LevelGeneralController.Instance.CheckConditionNew(item.Condition, component.Owner, EntityContext.Create(((ObjectBase)((EntityComponent)ActorComp).Entity).Id)))
			{
				ConditionalInteractMontage = item.Perform.Montage;
				if (item.Perform.NotInterruptMontageWhenFinishedInteract.HasValue)
				{
					NotInterrupMontageOnExit = item.Perform.NotInterruptMontageWhenFinishedInteract.Value;
				}
				break;
			}
		}
		if (string.IsNullOrEmpty(ConditionalInteractMontage))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(ConditionalInteractMontage, (Action<UAnimMontage, string>)((UAnimMontage? asset, string path) =>
		{
			if (asset != null && ((UnrealObject)asset).IsValid())
			{
				PlayMontage(new IPlayMontageParam
				{
					MontageAsset = asset
				});
				MontagePlaying = asset;
			}
		}), 100, "js_undefined");
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		EventSystem.Instance.RemoveWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnInteractPlotEnd, OnInteractPlotEnd);
		((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterActorComponent>().ClearInput();
		if (!NotInterrupMontageOnExit)
		{
			StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.5f,
				Montage = MontagePlaying
			});
			MontagePlaying = null;
		}
	}

	protected override void OnDestroy()
	{
	}

	private void OnInteractPlotEnd()
	{
		((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.Idle);
	}
}
