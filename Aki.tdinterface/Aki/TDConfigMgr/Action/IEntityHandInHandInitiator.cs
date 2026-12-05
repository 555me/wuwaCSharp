using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityHandInHandInitiator : IHandInHandInitiatorType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEntityHandInHandInitiator? FbInstance;

	protected new IEntityHandInHandInitiator_SetValue? PocoInterface;

	public override EHandInHandInitiatorType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHandInHandInitiatorType.Player;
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

	private IEntityHandInHandInitiator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityHandInHandInitiator 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityHandInHandInitiator_SetValue());
	}

	public static IEntityHandInHandInitiator Create(Aki.TDConfigMgr.Action.Fb.IEntityHandInHandInitiator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityHandInHandInitiator
		{
			FbInstance = instance
		};
	}

	public static IEntityHandInHandInitiator CreateFromSetValue(IEntityHandInHandInitiator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityHandInHandInitiator
		{
			PocoInterface = value
		};
	}

	public new IEntityHandInHandInitiator_SetValue ToSetValue()
	{
		return new IEntityHandInHandInitiator_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
