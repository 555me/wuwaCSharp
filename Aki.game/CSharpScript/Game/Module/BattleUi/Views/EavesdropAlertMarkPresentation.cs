using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class EavesdropAlertMarkPresentation : IAlertMarkPresentation
{
	private readonly Dictionary<int, EavesdropMark> Marks = new Dictionary<int, EavesdropMark>();

	private readonly IAlertMarkPresentationContext Context;

	private bool HudVisible;

	private bool SneakVisible = SneakController.Instance.IsSneaking;

	public EAlertnessType AlertnessType => EAlertnessType.Eavesdrop;

	public bool IsScreenSpace => false;

	public EavesdropAlertMarkPresentation(IAlertMarkPresentationContext context)
	{
		Context = context;
	}

	public void Initialize()
	{
		EventSystem.Instance.Add<int>(EEventName.OnEavesdropFound, OnEavesdropFound);
		EventSystem.Instance.Add(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Add(EEventName.SneakEnd, (Action)OnSneakEnd);
	}

	public EAlertMarkApplyResult Apply(int entityId)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Marks.ContainsKey(entityId))
		{
			return EAlertMarkApplyResult.Applied;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		CharacterActorComponent characterActorComponent = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		BaseTagComponent baseTagComponent = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
		CharacterAiComponent characterAiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid || characterAiComponent == null || !((EntityComponent)characterAiComponent).Valid)
		{
			return EAlertMarkApplyResult.Retry;
		}
		Nullable aiAlertConfig = characterAiComponent.AiController.AiAlert.AiAlertConfig;
		int? num;
		if (!aiAlertConfig.HasValue)
		{
			num = null;
		}
		else
		{
			AiAlert valueOrDefault = aiAlertConfig.GetValueOrDefault();
			num = valueOrDefault.ShowDist;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return EAlertMarkApplyResult.Ignored;
		}
		EavesdropMark eavesdropMark = new EavesdropMark(entityId, OnEndFinished);
		eavesdropMark.Initialize(UiLayer.Instance.WorldSpaceUiRootItem, num2.Value);
		eavesdropMark.SetGameplayVisible(IsGameplayVisible());
		Marks[entityId] = eavesdropMark;
		return EAlertMarkApplyResult.Applied;
	}

	public void Remove(int entityId)
	{
		Marks.GetValueOrDefault(entityId)?.Destroy();
		Marks.Remove(entityId);
	}

	public void Tick()
	{
		if (!IsGameplayVisible())
		{
			return;
		}
		foreach (EavesdropMark value in Marks.Values)
		{
			value.Update();
		}
	}

	public void SetHudVisible(bool visible)
	{
		HudVisible = visible;
		RefreshMarksVisible();
	}

	public void Reset()
	{
		EventSystem.Instance.Remove(EEventName.OnEavesdropFound, (Delegate)new Action<int>(OnEavesdropFound));
		EventSystem.Instance.Remove(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Remove(EEventName.SneakEnd, (Action)OnSneakEnd);
		foreach (EavesdropMark value in Marks.Values)
		{
			value.Destroy();
		}
		Marks.Clear();
	}

	private void OnEavesdropFound(int foundEntityId)
	{
		Context.EnsureAlertMarkApplied(foundEntityId);
		foreach (var (num2, eavesdropMark2) in Marks)
		{
			if (num2 == foundEntityId)
			{
				eavesdropMark2.PlayFoundSeq();
			}
			else
			{
				eavesdropMark2.PlayEndSeq();
			}
		}
	}

	private void OnEndFinished(int entityId)
	{
		AlertMarkModel.Instance.RemoveAlertMark(entityId, EAlertnessType.Eavesdrop);
		Remove(entityId);
	}

	private bool IsGameplayVisible()
	{
		if (HudVisible)
		{
			return SneakVisible;
		}
		return false;
	}

	private void RefreshMarksVisible()
	{
		bool gameplayVisible = IsGameplayVisible();
		foreach (EavesdropMark value in Marks.Values)
		{
			value.SetGameplayVisible(gameplayVisible);
		}
	}

	private void OnSneakStart()
	{
		SneakVisible = true;
		RefreshMarksVisible();
	}

	private void OnSneakEnd()
	{
		SneakVisible = false;
		RefreshMarksVisible();
	}
}
