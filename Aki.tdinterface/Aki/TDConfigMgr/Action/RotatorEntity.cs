using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RotatorEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RotatorEntity? FbInstance;

	protected RotatorEntity_SetValue? PocoInterface;

	public virtual ITargetEntityType Entity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entity;
			}
			return PocoInterface?.Entity;
		}
		set
		{
			GetOrCreatePoco().Entity = value;
		}
	}

	private RotatorEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RotatorEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RotatorEntity_SetValue());
	}

	public static RotatorEntity Create(Aki.TDConfigMgr.Action.Fb.RotatorEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RotatorEntity
		{
			FbInstance = instance
		};
	}

	public static RotatorEntity CreateFromSetValue(RotatorEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RotatorEntity
		{
			PocoInterface = value
		};
	}

	public RotatorEntity_SetValue ToSetValue()
	{
		return new RotatorEntity_SetValue
		{
			Entity = Entity
		};
	}
}
