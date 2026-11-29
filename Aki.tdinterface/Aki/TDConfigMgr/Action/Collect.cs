using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Collect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Collect? FbInstance;

	protected Collect_SetValue? PocoInterface;

	public virtual int? TargetEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntity;
			}
			return PocoInterface?.TargetEntity;
		}
		set
		{
			GetOrCreatePoco().TargetEntity = value;
		}
	}

	private Collect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Collect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Collect_SetValue());
	}

	public static Collect Create(Aki.TDConfigMgr.Action.Fb.Collect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Collect
		{
			FbInstance = instance
		};
	}

	public static Collect CreateFromSetValue(Collect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Collect
		{
			PocoInterface = value
		};
	}

	public Collect_SetValue ToSetValue()
	{
		return new Collect_SetValue
		{
			TargetEntity = TargetEntity
		};
	}
}
