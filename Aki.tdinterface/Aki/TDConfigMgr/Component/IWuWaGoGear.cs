using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoGear : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoGear? FbInstance;

	protected new IWuWaGoGear_SetValue? PocoInterface;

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

	public virtual List<int> GridEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GridEntityIds;
			}
			return PocoInterface?.GridEntityIds;
		}
		set
		{
			GetOrCreatePoco().GridEntityIds = value;
		}
	}

	private IWuWaGoGear_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoGear 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoGear_SetValue());
	}

	public static IWuWaGoGear Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoGear? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoGear
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoGear CreateFromSetValue(IWuWaGoGear_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoGear
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoGear_SetValue ToSetValue()
	{
		return new IWuWaGoGear_SetValue
		{
			Type = Type,
			GridEntityIds = GridEntityIds
		};
	}
}
