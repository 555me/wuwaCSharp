using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemAutoPlayConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkItemAutoPlayConfig? FbInstance;

	protected ITalkItemAutoPlayConfig_SetValue? PocoInterface;

	private ITalkItemDisableAutoSelectOptionGroup _DisableAutoSelectOptionGroupCache;

	private bool _DisableAutoSelectOptionGroupInited;

	public virtual ITalkItemDisableAutoSelectOptionGroup? DisableAutoSelectOptionGroup
	{
		get
		{
			if (_DisableAutoSelectOptionGroupInited)
			{
				return _DisableAutoSelectOptionGroupCache;
			}
			_DisableAutoSelectOptionGroupInited = true;
			if (FbInstance != null)
			{
				_DisableAutoSelectOptionGroupCache = ITalkItemDisableAutoSelectOptionGroup.Create(FbInstance.DisableAutoSelectOptionGroup);
			}
			else
			{
				_DisableAutoSelectOptionGroupCache = PocoInterface?.DisableAutoSelectOptionGroup;
			}
			return _DisableAutoSelectOptionGroupCache;
		}
		set
		{
			GetOrCreatePoco().DisableAutoSelectOptionGroup = value;
			_DisableAutoSelectOptionGroupInited = false;
		}
	}

	private ITalkItemAutoPlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemAutoPlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemAutoPlayConfig_SetValue());
	}

	public static ITalkItemAutoPlayConfig Create(Aki.TDConfigMgr.Action.Fb.ITalkItemAutoPlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemAutoPlayConfig
		{
			FbInstance = instance
		};
	}

	public static ITalkItemAutoPlayConfig CreateFromSetValue(ITalkItemAutoPlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemAutoPlayConfig
		{
			PocoInterface = value
		};
	}

	public ITalkItemAutoPlayConfig_SetValue ToSetValue()
	{
		return new ITalkItemAutoPlayConfig_SetValue
		{
			DisableAutoSelectOptionGroup = DisableAutoSelectOptionGroup
		};
	}
}
