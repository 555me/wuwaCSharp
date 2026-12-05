using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneItemAttributeComponent : IComponentBase
{
	private ISceneItemAttributeComponent Instance;

	private List<int>? _DefaultTagsCache;

	private bool _DefaultTagsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual string AttributeType => Instance.AttributeType;

	public virtual List<int>? DefaultTags
	{
		get
		{
			if (_DefaultTagsInited)
			{
				return _DefaultTagsCache;
			}
			_DefaultTagsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int defaultTagsLength = Instance.DefaultTagsLength;
			_DefaultTagsCache = new List<int>(defaultTagsLength);
			for (int i = 0; i < defaultTagsLength; i++)
			{
				_DefaultTagsCache.Add(Instance.DefaultTags(i));
			}
			return _DefaultTagsCache;
		}
	}

	public static SceneItemAttributeComponent Create(ISceneItemAttributeComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneItemAttributeComponent
		{
			Instance = instance.Value
		};
	}
}
