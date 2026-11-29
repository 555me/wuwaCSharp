using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientFollowShooterLeisureInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientFollowShooterLeisureInteract? FbInstance;

	protected ClientFollowShooterLeisureInteract_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual IClientFollowShooterLeisureInteractType InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private ClientFollowShooterLeisureInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientFollowShooterLeisureInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientFollowShooterLeisureInteract_SetValue());
	}

	public static ClientFollowShooterLeisureInteract Create(Aki.TDConfigMgr.Action.Fb.ClientFollowShooterLeisureInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientFollowShooterLeisureInteract
		{
			FbInstance = instance
		};
	}

	public static ClientFollowShooterLeisureInteract CreateFromSetValue(ClientFollowShooterLeisureInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientFollowShooterLeisureInteract
		{
			PocoInterface = value
		};
	}

	public ClientFollowShooterLeisureInteract_SetValue ToSetValue()
	{
		return new ClientFollowShooterLeisureInteract_SetValue
		{
			Id = Id,
			InteractType = InteractType
		};
	}
}
