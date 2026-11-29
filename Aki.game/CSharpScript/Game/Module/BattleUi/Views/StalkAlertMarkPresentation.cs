using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class StalkAlertMarkPresentation : IAlertMarkPresentation
{
	private readonly Dictionary<int, StalkAlertMark> Marks = new Dictionary<int, StalkAlertMark>();

	private readonly IAlertMarkPresentationContext Context;

	public EAlertnessType AlertnessType => EAlertnessType.Stalk;

	public bool IsScreenSpace => true;

	public StalkAlertMarkPresentation(IAlertMarkPresentationContext context)
	{
		Context = context;
	}

	public void Initialize()
	{
		EventSystem.Instance.Add<int>(EEventName.OnStalkFound, OnStalkFound);
		EventSystem.Instance.Add(EEventName.OnStalkFailed, (Action)OnStalkFailed);
	}

	public EAlertMarkApplyResult Apply(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
		CharacterAiComponent characterAiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid || characterAiComponent == null || !((EntityComponent)characterAiComponent).Valid)
		{
			return EAlertMarkApplyResult.Retry;
		}
		if (!Marks.ContainsKey(entityId))
		{
			Marks[entityId] = new StalkAlertMark(Context.ParentItem, entityId);
		}
		return EAlertMarkApplyResult.Applied;
	}

	public void Remove(int entityId)
	{
		Marks.GetValueOrDefault(entityId)?.Destroy();
		Marks.Remove(entityId);
	}

	public void Tick()
	{
		foreach (StalkAlertMark value in Marks.Values)
		{
			if (value.CheckShowUiCondition())
			{
				value.Update();
			}
		}
	}

	public bool HasMarks()
	{
		return Marks.Count > 0;
	}

	public void Reset()
	{
		EventSystem.Instance.Remove(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound));
		EventSystem.Instance.Remove(EEventName.OnStalkFailed, (Action)OnStalkFailed);
		foreach (StalkAlertMark value in Marks.Values)
		{
			value.Destroy();
		}
		Marks.Clear();
	}

	private void OnStalkFound(int entityId)
	{
		Context.EnsureAlertMarkApplied(entityId);
		StalkAlertMark valueOrDefault = Marks.GetValueOrDefault(entityId);
		if (valueOrDefault != null)
		{
			valueOrDefault.SetAlertIcon("SP_ComIconSign");
			valueOrDefault.RefreshAlertValue();
			valueOrDefault.StopUpdateAlertValue();
			valueOrDefault.ActivateFoundEffect();
		}
	}

	private void OnStalkFailed()
	{
		AlertMarkModel.Instance.RemoveAllByType(EAlertnessType.Stalk);
	}
}
