using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.NewWorld.SceneItem.ExploreInteractiveCondition;

public class QuantumDiffusionConditionListener : CustomConditionListener
{
	public QuantumDiffusionConditionListener(Action<bool> onConditionChange)
		: base(onConditionChange)
	{
	}

	public override bool CheckCondition()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		PlayerFollowableComponent playerFollowableComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerFollowableComponent>() : null);
		if (playerFollowableComponent == null)
		{
			return false;
		}
		EntityHandle follower = playerFollowableComponent.GetFollower();
		if (follower == null || !follower.IsInit)
		{
			return false;
		}
		if (!playerFollowableComponent.IsFollowerEnable())
		{
			return false;
		}
		return ((Entity)follower.Entity).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["辅助机.量子转换.持有中"]) ?? false;
	}

	public override void SetListenerEnable(bool enable)
	{
		if (enable)
		{
			AddEvents();
		}
		else
		{
			RemoveEvents();
		}
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.Has<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange))
		{
			EventSystem.Instance.Add<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange);
		}
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange))
		{
			EventSystem.Instance.Remove<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange);
		}
	}

	private void OnPlayerFollowerEnableChange(bool isEnable)
	{
		OnConditionChange?.Invoke(CheckCondition());
	}
}
