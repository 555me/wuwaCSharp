using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandBookGrantEmojiOption : IHandBookProgressOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandBookGrantEmojiOption Instance;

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

	public static IHandBookGrantEmojiOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandBookGrantEmojiOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandBookGrantEmojiOption
		{
			Instance = instance.Value
		};
	}
}
