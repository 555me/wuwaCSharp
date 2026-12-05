using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FollowItemComponent : HotKeyComponent
{
	public FollowItemComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	public void ResetFollowItem()
	{
	}

	public void FollowItem(UUIItem item, int length)
	{
	}

	public void OnInteractionHintChangeItemCountEvent(int length)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
	}
}
