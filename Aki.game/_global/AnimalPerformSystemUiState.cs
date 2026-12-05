using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;

public class AnimalPerformSystemUiState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null) : AnimalPerformStateBase(owner, state, stateMachine)
{
	private readonly Dictionary<int, string> DeliveryPropsConfig = new Dictionary<int, string>();

	private bool IsViewOpening;

	private EUiViewName? UiViewName;

	public EUiViewName? SystemUiViewName
	{
		get
		{
			return UiViewName;
		}
		set
		{
			UiViewName = value;
		}
	}

	protected override void OnEnter(EAnimalPerformState? lastState)
	{
		if (EcologicalInterface != null && UiViewName.HasValue)
		{
			if (UiManager.Instance.IsViewShow(UiViewName.Value))
			{
				OnOpenView(UiViewName.Value, 0);
			}
			else
			{
				IsViewOpening = false;
				EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
			}
			if (lastState == EAnimalPerformState.Born)
			{
				AnimalEcologicalInterface.StateMachineInitializationComplete();
			}
			BaseTagComponent component = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<BaseTagComponent>();
			if (component != null)
			{
				ProcessGameplayTag(component);
			}
			EcologicalInterface.SystemUiStart();
		}
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		if (EcologicalInterface != null)
		{
			((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "AnimalPerformSystemUiState OnExit");
			EcologicalInterface.SystemUiEnd();
			((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<BaseTagComponent>()?.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.系统UI"]);
			IsViewOpening = false;
			UiViewName = null;
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (UiViewName.HasValue && !(UiViewName != viewName))
		{
			if (!IsViewOpening)
			{
				EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
			}
			IsViewOpening = true;
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
			EventSystem.Instance.Add<int>(EEventName.OnDeliveryProps, OnDeliveryProps);
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (UiViewName.HasValue && !(UiViewName != viewName))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
			EventSystem.Instance.Remove<int>(EEventName.OnDeliveryProps, OnDeliveryProps);
			((StateBase<Entity, EAnimalPerformState>)(object)this).StateMachine.Switch(EAnimalPerformState.Stand);
		}
	}

	public void InitFeedingAnimalConfig(int[] itemIds, string[] gameplayTags)
	{
		if (itemIds == null || gameplayTags == null)
		{
			return;
		}
		int num = itemIds.Length;
		for (int i = 0; i < num; i++)
		{
			int key = itemIds[i];
			string value = gameplayTags[i];
			if (!string.IsNullOrEmpty(value))
			{
				DeliveryPropsConfig[key] = value;
			}
		}
	}

	private void OnDeliveryProps(int itemId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (itemId != 0 && DeliveryPropsConfig.TryGetValue(itemId, out string value))
		{
			Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(value);
			EcologicalInterface.FeedStart(gameplayTagByName.Value);
		}
	}

	private void ProcessGameplayTag(BaseTagComponent gameplayTagComponent)
	{
		if (gameplayTagComponent != null && ((EntityComponent)gameplayTagComponent).Valid)
		{
			if (gameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]))
			{
				gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]);
				gameplayTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
			}
			if (gameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.坐下"]))
			{
				gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.坐下"]);
				gameplayTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
			}
			if (gameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下"]))
			{
				gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下"]);
				gameplayTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下起身"]);
			}
			gameplayTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.系统UI"]);
		}
	}
}
