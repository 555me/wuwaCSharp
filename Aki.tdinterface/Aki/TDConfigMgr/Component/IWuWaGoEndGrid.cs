using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoEndGrid : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoEndGrid? FbInstance;

	protected new IWuWaGoEndGrid_SetValue? PocoInterface;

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

	private IWuWaGoEndGrid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoEndGrid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoEndGrid_SetValue());
	}

	public static IWuWaGoEndGrid Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoEndGrid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoEndGrid
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoEndGrid CreateFromSetValue(IWuWaGoEndGrid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoEndGrid
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoEndGrid_SetValue ToSetValue()
	{
		return new IWuWaGoEndGrid_SetValue
		{
			Type = Type,
			LinkData = LinkData
		};
	}
}
