using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbPlayerOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.IBvbPlayerOperationType? FbInstance;

	protected IBvbPlayerOperationType_SetValue? PocoInterface;

	public virtual EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBvbPlayerOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbPlayerOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbPlayerOperationType_SetValue());
	}

	public static IBvbPlayerOperationType Create(Aki.TDConfigMgr.Action.Fb.IBvbPlayerOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbPlayerOperationType
		{
			FbInstance = instance
		};
	}

	public static IBvbPlayerOperationType CreateFromSetValue(IBvbPlayerOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbPlayerOperationType
		{
			PocoInterface = value
		};
	}

	public IBvbPlayerOperationType_SetValue ToSetValue()
	{
		return new IBvbPlayerOperationType_SetValue
		{
			Type = Type
		};
	}
}
