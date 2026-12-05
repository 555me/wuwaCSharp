using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SeqEventAddTagToSelf : ActionParams
{
	private ISeqEventAddTagToSelf Instance;

	private List<int> _TagsCache;

	private bool _TagsInited;

	public virtual List<int> Tags
	{
		get
		{
			if (_TagsInited)
			{
				return _TagsCache;
			}
			_TagsInited = true;
			int tagsLength = Instance.TagsLength;
			_TagsCache = new List<int>(tagsLength);
			for (int i = 0; i < tagsLength; i++)
			{
				_TagsCache.Add(Instance.Tags(i));
			}
			return _TagsCache;
		}
	}

	public static SeqEventAddTagToSelf Create(ISeqEventAddTagToSelf? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SeqEventAddTagToSelf
		{
			Instance = instance.Value
		};
	}
}
