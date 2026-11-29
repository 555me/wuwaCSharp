using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenGravity : ISetTeleControlConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenGravity? FbInstance;

	protected new IOpenGravity_SetValue? PocoInterface;

	public override ESetTeleControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetTeleControlType.OpenGravity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int EntityId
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

	public virtual int? PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			return PocoInterface?.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private IOpenGravity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenGravity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenGravity_SetValue());
	}

	public static IOpenGravity Create(Aki.TDConfigMgr.Action.Fb.IOpenGravity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenGravity
		{
			FbInstance = instance
		};
	}

	public static IOpenGravity CreateFromSetValue(IOpenGravity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenGravity
		{
			PocoInterface = value
		};
	}

	public new IOpenGravity_SetValue ToSetValue()
	{
		return new IOpenGravity_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			PositionEntityId = PositionEntityId
		};
	}
}
