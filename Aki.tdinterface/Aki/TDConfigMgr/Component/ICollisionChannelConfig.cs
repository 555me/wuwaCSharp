using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICollisionChannelConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICollisionChannelConfig? FbInstance;

	protected ICollisionChannelConfig_SetValue? PocoInterface;

	private IOverrideCollisionChannel _OverrideCollisionChannelCache;

	private bool _OverrideCollisionChannelInited;

	public virtual IOverrideCollisionChannel? OverrideCollisionChannel
	{
		get
		{
			if (_OverrideCollisionChannelInited)
			{
				return _OverrideCollisionChannelCache;
			}
			_OverrideCollisionChannelInited = true;
			if (FbInstance != null)
			{
				_OverrideCollisionChannelCache = IOverrideCollisionChannel.Create(FbInstance.OverrideCollisionChannel);
			}
			else
			{
				_OverrideCollisionChannelCache = PocoInterface?.OverrideCollisionChannel;
			}
			return _OverrideCollisionChannelCache;
		}
		set
		{
			GetOrCreatePoco().OverrideCollisionChannel = value;
			_OverrideCollisionChannelInited = false;
		}
	}

	private ICollisionChannelConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICollisionChannelConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICollisionChannelConfig_SetValue());
	}

	public static ICollisionChannelConfig Create(Aki.TDConfigMgr.Component.Fb.ICollisionChannelConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICollisionChannelConfig
		{
			FbInstance = instance
		};
	}

	public static ICollisionChannelConfig CreateFromSetValue(ICollisionChannelConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICollisionChannelConfig
		{
			PocoInterface = value
		};
	}

	public ICollisionChannelConfig_SetValue ToSetValue()
	{
		return new ICollisionChannelConfig_SetValue
		{
			OverrideCollisionChannel = OverrideCollisionChannel
		};
	}
}
