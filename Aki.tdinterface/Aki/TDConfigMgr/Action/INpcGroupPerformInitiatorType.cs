using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupPerformInitiatorType
{
	protected Aki.TDConfigMgr.Action.Fb.INpcGroupPerformInitiatorType? FbInstance;

	protected INpcGroupPerformInitiatorType_SetValue? PocoInterface;

	public virtual ENpcGroupPerformInitiatorType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformInitiatorType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcGroupPerformInitiatorType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupPerformInitiatorType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupPerformInitiatorType_SetValue());
	}

	public static INpcGroupPerformInitiatorType Create(Aki.TDConfigMgr.Action.Fb.INpcGroupPerformInitiatorType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupPerformInitiatorType
		{
			FbInstance = instance
		};
	}

	public static INpcGroupPerformInitiatorType CreateFromSetValue(INpcGroupPerformInitiatorType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupPerformInitiatorType
		{
			PocoInterface = value
		};
	}

	public INpcGroupPerformInitiatorType_SetValue ToSetValue()
	{
		return new INpcGroupPerformInitiatorType_SetValue
		{
			Type = Type
		};
	}
}
