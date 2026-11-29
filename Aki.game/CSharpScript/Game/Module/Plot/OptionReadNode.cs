using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot;

internal class OptionReadNode
{
	public readonly List<int> DependencyGroupIndices = new List<int>();

	public readonly int TalkItemId;

	public readonly int OptionIndex;

	public OptionReadNode(int talkItemId, int optionIndex)
	{
		TalkItemId = talkItemId;
		OptionIndex = optionIndex;
	}
}
