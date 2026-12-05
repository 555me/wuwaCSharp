using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

internal class OptionReadGroup
{
	public readonly List<int> OptionNodeIndices = new List<int>();

	public readonly ITalkItem TalkItem;

	public readonly int TalkItemIndex;

	public OptionReadGroup(ITalkItem talkItem, int talkItemIndex)
	{
		TalkItem = talkItem;
		TalkItemIndex = talkItemIndex;
	}
}
