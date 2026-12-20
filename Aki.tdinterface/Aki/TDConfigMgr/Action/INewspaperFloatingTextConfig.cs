using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INewspaperFloatingTextConfig
{
	protected Aki.TDConfigMgr.Action.Fb.INewspaperFloatingTextConfig? FbInstance;

	protected INewspaperFloatingTextConfig_SetValue? PocoInterface;

	public virtual string TextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TextKey;
		}
		set
		{
			GetOrCreatePoco().TextKey = value;
		}
	}

	public virtual string UiPrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiPrefabId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.UiPrefabId;
		}
		set
		{
			GetOrCreatePoco().UiPrefabId = value;
		}
	}

	private INewspaperFloatingTextConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INewspaperFloatingTextConfig_SetValue());
	}

	public static INewspaperFloatingTextConfig Create(Aki.TDConfigMgr.Action.Fb.INewspaperFloatingTextConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewspaperFloatingTextConfig
		{
			FbInstance = instance
		};
	}

	public static INewspaperFloatingTextConfig CreateFromSetValue(INewspaperFloatingTextConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewspaperFloatingTextConfig
		{
			PocoInterface = value
		};
	}

	public INewspaperFloatingTextConfig_SetValue ToSetValue()
	{
		return new INewspaperFloatingTextConfig_SetValue
		{
			TextKey = TextKey,
			UiPrefabId = UiPrefabId
		};
	}
}
