using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TargetPartCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetPartCondition Instance;

	private List<string> _TagsCache;

	private bool _TagsInited;

	public virtual List<string> Tags
	{
		get
		{
			if (_TagsInited)
			{
				return _TagsCache;
			}
			_TagsInited = true;
			int tagsLength = Instance.TagsLength;
			_TagsCache = new List<string>(tagsLength);
			for (int i = 0; i < tagsLength; i++)
			{
				_TagsCache.Add(Instance.Tags(i));
			}
			return _TagsCache;
		}
	}

	public static ITakePhoto2TargetPartCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetPartCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TargetPartCondition
		{
			Instance = instance.Value
		};
	}
}
