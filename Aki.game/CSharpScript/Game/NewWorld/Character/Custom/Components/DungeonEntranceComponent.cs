using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace CSharpScript.Game.NewWorld.Character.Custom.Components;

public class DungeonEntranceComponent : EntityComponent
{
	private SceneItemStateComponent? StateComponent;

	private List<Action>? RestoreCbList;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		StateComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		RestoreCbList = new List<Action>();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(OnEntityStateChange));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnEntityStatePrechangeInSequence));
		HandlePerformanceState();
		return true;
	}

	protected override void OnActivate()
	{
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(OnEntityStateChange));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStatePreChangeInSequence, (Delegate)new Action<int>(OnEntityStatePrechangeInSequence));
		RestoreCbList = null;
		return true;
	}

	private void OnEntityStateChange(int stateId, bool isReady)
	{
		HandlePerformanceState();
	}

	private void OnEntityStatePrechangeInSequence(int stateId)
	{
		HandlePerformanceState(stateId);
	}

	public void RegisterRestoreCb(Action cb)
	{
		RestoreCbList.Add(cb);
	}

	public void Restore()
	{
		if (RestoreCbList == null || RestoreCbList.Count == 0)
		{
			return;
		}
		foreach (Action restoreCb in RestoreCbList)
		{
			restoreCb();
		}
		RestoreCbList.Clear();
	}

	private void HandlePerformanceState(int? stateId = null)
	{
		if (stateId.HasValue && stateId != 0)
		{
			if (stateId == GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"])
			{
				StateComponent.ChangePerformanceState(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.激活"], isForce: false, isCheck: false);
			}
			return;
		}
		SceneItemStateComponent.ESceneItemState? eSceneItemState = StateComponent?.State;
		if (eSceneItemState.HasValue && eSceneItemState == SceneItemStateComponent.ESceneItemState.Active)
		{
			StateComponent.ChangePerformanceState(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.激活"], isForce: false, isCheck: false);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		DungeonEntranceComponent dungeonEntranceComponent = (DungeonEntranceComponent)(object)componentTemplate;
		if (dungeonEntranceComponent.StateComponent == null)
		{
			StateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComponent), "StateComponent"))
		{
			return false;
		}
		if (dungeonEntranceComponent.RestoreCbList == null)
		{
			RestoreCbList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RestoreCbList), "RestoreCbList"))
		{
			return false;
		}
		return true;
	}
}
