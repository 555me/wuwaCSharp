using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoSpikeTrap : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoSpikeTrap? FbInstance;

	protected new IWuWaGoSpikeTrap_SetValue? PocoInterface;

	private IWuWaGoGridLinkData _LinkDataCache;

	private bool _LinkDataInited;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IWuWaGoGridLinkData LinkData
	{
		get
		{
			if (_LinkDataInited)
			{
				return _LinkDataCache;
			}
			_LinkDataInited = true;
			if (FbInstance != null)
			{
				_LinkDataCache = IWuWaGoGridLinkData.Create(FbInstance.LinkData);
			}
			else
			{
				_LinkDataCache = PocoInterface?.LinkData;
			}
			return _LinkDataCache;
		}
		set
		{
			GetOrCreatePoco().LinkData = value;
			_LinkDataInited = false;
		}
	}

	private IWuWaGoSpikeTrap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoSpikeTrap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoSpikeTrap_SetValue());
	}

	public static IWuWaGoSpikeTrap Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoSpikeTrap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoSpikeTrap
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoSpikeTrap CreateFromSetValue(IWuWaGoSpikeTrap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoSpikeTrap
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoSpikeTrap_SetValue ToSetValue()
	{
		return new IWuWaGoSpikeTrap_SetValue
		{
			Type = Type,
			LinkData = LinkData
		};
	}
}
