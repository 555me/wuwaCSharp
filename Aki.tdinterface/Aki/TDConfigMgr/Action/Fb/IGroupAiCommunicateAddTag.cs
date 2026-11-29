using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGroupAiCommunicateAddTag : IGroupAiCommunicateMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGroupAiCommunicateAddTag Instance;

	private List<string> _TagsCache;

	private bool _TagsInited;

	public override EGroupAiCommunicateType Type => (EGroupAiCommunicateType)Instance.Type;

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

	public static IGroupAiCommunicateAddTag Create(Aki.UniverseEditor.Interface.Fbs.Action.IGroupAiCommunicateAddTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiCommunicateAddTag
		{
			Instance = instance.Value
		};
	}
}
