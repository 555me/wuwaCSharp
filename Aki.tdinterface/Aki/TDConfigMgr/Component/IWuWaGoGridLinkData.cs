using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoGridLinkData
{
	protected Aki.TDConfigMgr.Component.Fb.IWuWaGoGridLinkData? FbInstance;

	protected IWuWaGoGridLinkData_SetValue? PocoInterface;

	public virtual EWuWaGoGridLinkType GridLinkType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GridLinkType;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoGridLinkType.EmptyGrid;
			}
			return PocoInterface.GridLinkType;
		}
		set
		{
			GetOrCreatePoco().GridLinkType = value;
		}
	}

	public virtual EWuWaGoGridRotationType RotationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationType;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoGridRotationType.Front;
			}
			return PocoInterface.RotationType;
		}
		set
		{
			GetOrCreatePoco().RotationType = value;
		}
	}

	private IWuWaGoGridLinkData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoGridLinkData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoGridLinkData_SetValue());
	}

	public static IWuWaGoGridLinkData Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoGridLinkData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoGridLinkData
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoGridLinkData CreateFromSetValue(IWuWaGoGridLinkData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoGridLinkData
		{
			PocoInterface = value
		};
	}

	public IWuWaGoGridLinkData_SetValue ToSetValue()
	{
		return new IWuWaGoGridLinkData_SetValue
		{
			GridLinkType = GridLinkType,
			RotationType = RotationType
		};
	}
}
