using System;

namespace CSharpScript.Game.NewWorld.SceneItem.ExploreInteractiveCondition;

public abstract class CustomConditionListener
{
	protected Action<bool>? OnConditionChange;

	public CustomConditionListener(Action<bool> onConditionChange)
	{
		OnConditionChange = onConditionChange;
	}

	public abstract bool CheckCondition();

	public abstract void SetListenerEnable(bool enable);

	public void Clear()
	{
		SetListenerEnable(enable: false);
		OnConditionChange = null;
	}
}
