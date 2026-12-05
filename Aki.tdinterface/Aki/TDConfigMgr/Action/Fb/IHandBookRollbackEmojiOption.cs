using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandBookRollbackEmojiOption : IHandBookProgressOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandBookRollbackEmojiOption Instance;

	private List<int> _EmojiIdsCache;

	private bool _EmojiIdsInited;

	public override EHandBookProgressType Type => (EHandBookProgressType)Instance.Type;

	public virtual List<int> EmojiIds
	{
		get
		{
			if (_EmojiIdsInited)
			{
				return _EmojiIdsCache;
			}
			_EmojiIdsInited = true;
			int emojiIdsLength = Instance.EmojiIdsLength;
			_EmojiIdsCache = new List<int>(emojiIdsLength);
			for (int i = 0; i < emojiIdsLength; i++)
			{
				_EmojiIdsCache.Add(Instance.EmojiIds(i));
			}
			return _EmojiIdsCache;
		}
	}

	public static IHandBookRollbackEmojiOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandBookRollbackEmojiOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandBookRollbackEmojiOption
		{
			Instance = instance.Value
		};
	}
}
