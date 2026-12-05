using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientChangeTeamPosition : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientChangeTeamPosition? FbInstance;

	protected ClientChangeTeamPosition_SetValue? PocoInterface;

	public virtual int PositionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionId;
		}
		set
		{
			GetOrCreatePoco().PositionId = value;
		}
	}

	private ClientChangeTeamPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientChangeTeamPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientChangeTeamPosition_SetValue());
	}

	public static ClientChangeTeamPosition Create(Aki.TDConfigMgr.Action.Fb.ClientChangeTeamPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientChangeTeamPosition
		{
			FbInstance = instance
		};
	}

	public static ClientChangeTeamPosition CreateFromSetValue(ClientChangeTeamPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientChangeTeamPosition
		{
			PocoInterface = value
		};
	}

	public ClientChangeTeamPosition_SetValue ToSetValue()
	{
		return new ClientChangeTeamPosition_SetValue
		{
			PositionId = PositionId
		};
	}
}
