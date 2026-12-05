using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExecuteTag : IInteractEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExecuteTag Instance;

	private List<int> _TagsCache;

	private bool _TagsInited;

	public override EInteractEffectType Type => (EInteractEffectType)Instance.Type;

	public override float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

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

	public static IExecuteTag Create(Aki.UniverseEditor.Interface.Fbs.Action.IExecuteTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExecuteTag
		{
			Instance = instance.Value
		};
	}
}
