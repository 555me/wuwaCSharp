using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INewspaperConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INewspaperConfig Instance;

	private INewspaperFloatingTextConfig? _FloatingTextConfigCache;

	private bool _FloatingTextConfigInited;

	public virtual INewspaperFloatingTextConfig? FloatingTextConfig
	{
		get
		{
			if (_FloatingTextConfigInited)
			{
				return _FloatingTextConfigCache;
			}
			_FloatingTextConfigInited = true;
			_FloatingTextConfigCache = INewspaperFloatingTextConfig.Create(Instance.FloatingTextConfig);
			return _FloatingTextConfigCache;
		}
	}

	public virtual string Texture => Instance.Texture;

	public static INewspaperConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.INewspaperConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewspaperConfig
		{
			Instance = instance.Value
		};
	}
}
