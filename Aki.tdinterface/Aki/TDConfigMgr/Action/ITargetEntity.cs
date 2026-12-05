using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITargetEntity : ITargetEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITargetEntity? FbInstance;

	protected new ITargetEntity_SetValue? PocoInterface;

	public override ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ITargetEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetEntity_SetValue());
	}

	public static ITargetEntity Create(Aki.TDConfigMgr.Action.Fb.ITargetEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetEntity
		{
			FbInstance = instance
		};
	}

	public static ITargetEntity CreateFromSetValue(ITargetEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetEntity
		{
			PocoInterface = value
		};
	}

	public new ITargetEntity_SetValue ToSetValue()
	{
		return new ITargetEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
