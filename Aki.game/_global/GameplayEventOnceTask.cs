using UnrealEngine;

public class GameplayEventOnceTask : IGameplayEventTask
{
	private int TagId;

	private TGameplayEventCallback? Callback;

	private BaseAbilityComponent? AbilityComponent;

	private bool Ended;

	public void StartTask(int tagId, TGameplayEventCallback callback, BaseAbilityComponent abilityComponent)
	{
		TagId = tagId;
		AbilityComponent = abilityComponent;
		Callback = (int eventTagId, FGameplayEventData payload) =>
		{
			EndTask();
			callback(eventTagId, payload);
		};
		abilityComponent.AddGameplayEventListener(tagId, Callback);
	}

	public void EndTask()
	{
		if (!Ended)
		{
			Ended = true;
			if (Callback != null)
			{
				AbilityComponent?.RemoveGameplayEventListener(TagId, Callback);
			}
			AbilityComponent = null;
			Callback = null;
		}
	}
}
