using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientSetPlayerOperationRestriction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientSetPlayerOperationRestriction? FbInstance;

	protected ClientSetPlayerOperationRestriction_SetValue? PocoInterface;

	public virtual EPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ClientSetPlayerOperationRestriction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientSetPlayerOperationRestriction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientSetPlayerOperationRestriction_SetValue());
	}

	public static ClientSetPlayerOperationRestriction Create(Aki.TDConfigMgr.Action.Fb.ClientSetPlayerOperationRestriction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientSetPlayerOperationRestriction
		{
			FbInstance = instance
		};
	}

	public static ClientSetPlayerOperationRestriction CreateFromSetValue(ClientSetPlayerOperationRestriction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientSetPlayerOperationRestriction
		{
			PocoInterface = value
		};
	}

	public ClientSetPlayerOperationRestriction_SetValue ToSetValue()
	{
		return new ClientSetPlayerOperationRestriction_SetValue
		{
			Type = Type
		};
	}
}
