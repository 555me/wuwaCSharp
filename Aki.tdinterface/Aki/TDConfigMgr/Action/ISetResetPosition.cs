using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetResetPosition : ISetTeleControlConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetResetPosition? FbInstance;

	protected new ISetResetPosition_SetValue? PocoInterface;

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

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private ISetResetPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetResetPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetResetPosition_SetValue());
	}

	public static ISetResetPosition Create(Aki.TDConfigMgr.Action.Fb.ISetResetPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetResetPosition
		{
			FbInstance = instance
		};
	}

	public static ISetResetPosition CreateFromSetValue(ISetResetPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetResetPosition
		{
			PocoInterface = value
		};
	}

	public new ISetResetPosition_SetValue ToSetValue()
	{
		return new ISetResetPosition_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			PositionEntityId = PositionEntityId
		};
	}
}
