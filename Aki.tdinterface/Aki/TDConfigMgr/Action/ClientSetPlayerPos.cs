using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientSetPlayerPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientSetPlayerPos? FbInstance;

	protected ClientSetPlayerPos_SetValue? PocoInterface;

	public virtual IClientTeleportConfig TelePortConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TelePortConfig;
			}
			return PocoInterface?.TelePortConfig;
		}
		set
		{
			GetOrCreatePoco().TelePortConfig = value;
		}
	}

	private ClientSetPlayerPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientSetPlayerPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientSetPlayerPos_SetValue());
	}

	public static ClientSetPlayerPos Create(Aki.TDConfigMgr.Action.Fb.ClientSetPlayerPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientSetPlayerPos
		{
			FbInstance = instance
		};
	}

	public static ClientSetPlayerPos CreateFromSetValue(ClientSetPlayerPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientSetPlayerPos
		{
			PocoInterface = value
		};
	}

	public ClientSetPlayerPos_SetValue ToSetValue()
	{
		return new ClientSetPlayerPos_SetValue
		{
			TelePortConfig = TelePortConfig
		};
	}
}
