using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityGroupFailureCondition
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityGroupFailureCondition? FbInstance;

	protected IEntityGroupFailureCondition_SetValue? PocoInterface;

	public virtual EEntityGroupFailureCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityGroupFailureCondition.SequentialState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEntityGroupFailureCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityGroupFailureCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityGroupFailureCondition_SetValue());
	}

	public static IEntityGroupFailureCondition Create(Aki.TDConfigMgr.Component.Fb.IEntityGroupFailureCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityGroupFailureCondition
		{
			FbInstance = instance
		};
	}

	public static IEntityGroupFailureCondition CreateFromSetValue(IEntityGroupFailureCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityGroupFailureCondition
		{
			PocoInterface = value
		};
	}

	public IEntityGroupFailureCondition_SetValue ToSetValue()
	{
		return new IEntityGroupFailureCondition_SetValue
		{
			Type = Type
		};
	}
}
