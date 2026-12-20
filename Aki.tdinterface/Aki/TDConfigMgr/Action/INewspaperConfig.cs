using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INewspaperConfig
{
	protected Aki.TDConfigMgr.Action.Fb.INewspaperConfig? FbInstance;

	protected INewspaperConfig_SetValue? PocoInterface;

	private INewspaperFloatingTextConfig _FloatingTextConfigCache;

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
			if (FbInstance != null)
			{
				_FloatingTextConfigCache = INewspaperFloatingTextConfig.Create(FbInstance.FloatingTextConfig);
			}
			else
			{
				_FloatingTextConfigCache = PocoInterface?.FloatingTextConfig;
			}
			return _FloatingTextConfigCache;
		}
		set
		{
			GetOrCreatePoco().FloatingTextConfig = value;
			_FloatingTextConfigInited = false;
		}
	}

	public virtual string Texture
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Texture;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Texture;
		}
		set
		{
			GetOrCreatePoco().Texture = value;
		}
	}

	private INewspaperConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INewspaperConfig_SetValue());
	}

	public static INewspaperConfig Create(Aki.TDConfigMgr.Action.Fb.INewspaperConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewspaperConfig
		{
			FbInstance = instance
		};
	}

	public static INewspaperConfig CreateFromSetValue(INewspaperConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewspaperConfig
		{
			PocoInterface = value
		};
	}

	public INewspaperConfig_SetValue ToSetValue()
	{
		return new INewspaperConfig_SetValue
		{
			FloatingTextConfig = FloatingTextConfig,
			Texture = Texture
		};
	}
}
