using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandBookRollbackEmojiOptionT
{
	public EHandBookProgressType Type { get; set; }

	public List<int> EmojiIds { get; set; }

	public IHandBookRollbackEmojiOptionT()
	{
		Type = EHandBookProgressType.GrantEmoji;
		EmojiIds = null;
	}
}
