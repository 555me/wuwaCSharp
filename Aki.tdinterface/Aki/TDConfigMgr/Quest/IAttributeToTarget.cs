using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAttributeToTarget
{
	protected Aki.TDConfigMgr.Quest.Fb.IAttributeToTarget? FbInstance;

	protected IAttributeToTarget_SetValue? PocoInterface;

	public virtual EAttributeToTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttributeToTarget.Health;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAttributeToTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAttributeToTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAttributeToTarget_SetValue());
	}

	public static IAttributeToTarget Create(Aki.TDConfigMgr.Quest.Fb.IAttributeToTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAttributeToTarget
		{
			FbInstance = instance
		};
	}

	public static IAttributeToTarget CreateFromSetValue(IAttributeToTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAttributeToTarget
		{
			PocoInterface = value
		};
	}

	public IAttributeToTarget_SetValue ToSetValue()
	{
		return new IAttributeToTarget_SetValue
		{
			Type = Type
		};
	}
}
