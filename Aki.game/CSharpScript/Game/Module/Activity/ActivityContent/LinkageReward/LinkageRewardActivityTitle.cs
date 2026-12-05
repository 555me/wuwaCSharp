using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

internal sealed class LinkageRewardActivityTitle : ActivityTitleTypeA
{
	private const int SubTitleComponentId = 3;

	public void ApplyLinkageSubTitleVisible(bool bVisible)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(bVisible);
		}
	}
}
