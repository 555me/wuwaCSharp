using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWordArtConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtConfig Instance;

	private INumberWordArtEffectiveTargetType? _EffectiveTargetCache;

	private bool _EffectiveTargetInited;

	private IWordArtDefaultResourceType? _ResourceCache;

	private bool _ResourceInited;

	public virtual INumberWordArtEffectiveTargetType EffectiveTarget
	{
		get
		{
			if (_EffectiveTargetInited)
			{
				return _EffectiveTargetCache;
			}
			_EffectiveTargetInited = true;
			_EffectiveTargetCache = INumberWordArtEffectiveTargetType.Create(Instance.EffectiveTarget);
			return _EffectiveTargetCache;
		}
	}

	public virtual IWordArtDefaultResourceType Resource
	{
		get
		{
			if (_ResourceInited)
			{
				return _ResourceCache;
			}
			_ResourceInited = true;
			_ResourceCache = IWordArtDefaultResourceType.Create(Instance.Resource);
			return _ResourceCache;
		}
	}

	public static IWordArtConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWordArtConfig
		{
			Instance = instance.Value
		};
	}
}
