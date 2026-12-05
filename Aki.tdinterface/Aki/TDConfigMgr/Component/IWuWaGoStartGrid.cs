using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoStartGrid : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoStartGrid? FbInstance;

	protected new IWuWaGoStartGrid_SetValue? PocoInterface;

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

	public virtual List<IWuWaGoHintStepBase>? HintSteps
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HintSteps;
			}
			return PocoInterface?.HintSteps;
		}
		set
		{
			GetOrCreatePoco().HintSteps = value;
		}
	}

	private IWuWaGoStartGrid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoStartGrid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoStartGrid_SetValue());
	}

	public static IWuWaGoStartGrid Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoStartGrid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoStartGrid
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoStartGrid CreateFromSetValue(IWuWaGoStartGrid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoStartGrid
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoStartGrid_SetValue ToSetValue()
	{
		return new IWuWaGoStartGrid_SetValue
		{
			Type = Type,
			LinkData = LinkData,
			HintSteps = HintSteps
		};
	}
}
