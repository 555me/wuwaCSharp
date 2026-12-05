using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWellStreamingRenderConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderConfig? FbInstance;

	protected IWellStreamingRenderConfig_SetValue? PocoInterface;

	private IWellStreamingRenderSelfConfig _SelfConfigCache;

	private bool _SelfConfigInited;

	private IWellStreamingRenderPointConfig _AsStreamPointConfigCache;

	private bool _AsStreamPointConfigInited;

	public virtual IWellStreamingRenderSelfConfig SelfConfig
	{
		get
		{
			if (_SelfConfigInited)
			{
				return _SelfConfigCache;
			}
			_SelfConfigInited = true;
			if (FbInstance != null)
			{
				_SelfConfigCache = IWellStreamingRenderSelfConfig.Create(FbInstance.SelfConfig);
			}
			else
			{
				_SelfConfigCache = PocoInterface?.SelfConfig;
			}
			return _SelfConfigCache;
		}
		set
		{
			GetOrCreatePoco().SelfConfig = value;
			_SelfConfigInited = false;
		}
	}

	public virtual IWellStreamingRenderPointConfig AsStreamPointConfig
	{
		get
		{
			if (_AsStreamPointConfigInited)
			{
				return _AsStreamPointConfigCache;
			}
			_AsStreamPointConfigInited = true;
			if (FbInstance != null)
			{
				_AsStreamPointConfigCache = IWellStreamingRenderPointConfig.Create(FbInstance.AsStreamPointConfig);
			}
			else
			{
				_AsStreamPointConfigCache = PocoInterface?.AsStreamPointConfig;
			}
			return _AsStreamPointConfigCache;
		}
		set
		{
			GetOrCreatePoco().AsStreamPointConfig = value;
			_AsStreamPointConfigInited = false;
		}
	}

	private IWellStreamingRenderConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWellStreamingRenderConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWellStreamingRenderConfig_SetValue());
	}

	public static IWellStreamingRenderConfig Create(Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWellStreamingRenderConfig
		{
			FbInstance = instance
		};
	}

	public static IWellStreamingRenderConfig CreateFromSetValue(IWellStreamingRenderConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWellStreamingRenderConfig
		{
			PocoInterface = value
		};
	}

	public IWellStreamingRenderConfig_SetValue ToSetValue()
	{
		return new IWellStreamingRenderConfig_SetValue
		{
			SelfConfig = SelfConfig,
			AsStreamPointConfig = AsStreamPointConfig
		};
	}
}
