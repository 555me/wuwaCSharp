using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandBookGrantEmojiOptionT
{
	public EHandBookProgressType Type { get; set; }

	public List<int> EmojiIds { get; set; }

	public IHandBookGrantEmojiOptionT()
	{
		Type = EHandBookProgressType.GrantEmoji;
		EmojiIds = null;
	}
}
