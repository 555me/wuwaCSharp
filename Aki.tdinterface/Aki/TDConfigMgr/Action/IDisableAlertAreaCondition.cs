using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableAlertAreaCondition
{
	protected Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaCondition? FbInstance;

	protected IDisableAlertAreaCondition_SetValue? PocoInterface;

	public virtual EDisableAlertAreaCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableAlertAreaCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableAlertAreaCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableAlertAreaCondition_SetValue());
	}

	public static IDisableAlertAreaCondition Create(Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableAlertAreaCondition
		{
			FbInstance = instance
		};
	}

	public static IDisableAlertAreaCondition CreateFromSetValue(IDisableAlertAreaCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableAlertAreaCondition
		{
			PocoInterface = value
		};
	}

	public IDisableAlertAreaCondition_SetValue ToSetValue()
	{
		return new IDisableAlertAreaCondition_SetValue
		{
			Type = Type
		};
	}
}
