using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicLevelPlayDarkTide : IDynamicLevelPlayTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicLevelPlayDarkTide Instance;

	private List<int> _SpotTagsCache;

	private bool _SpotTagsInited;

	public override EDynamicLevelPlayType Type => (EDynamicLevelPlayType)Instance.Type;

	public virtual List<int> SpotTags
	{
		get
		{
			if (_SpotTagsInited)
			{
				return _SpotTagsCache;
			}
			_SpotTagsInited = true;
			int spotTagsLength = Instance.SpotTagsLength;
			_SpotTagsCache = new List<int>(spotTagsLength);
			for (int i = 0; i < spotTagsLength; i++)
			{
				_SpotTagsCache.Add(Instance.SpotTags(i));
			}
			return _SpotTagsCache;
		}
	}

	public static IDynamicLevelPlayDarkTide Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicLevelPlayDarkTide? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicLevelPlayDarkTide
		{
			Instance = instance.Value
		};
	}
}
