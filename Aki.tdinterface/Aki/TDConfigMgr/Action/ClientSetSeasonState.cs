using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientSetSeasonState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientSetSeasonState? FbInstance;

	protected ClientSetSeasonState_SetValue? PocoInterface;

	public virtual int VolumeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VolumeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VolumeId;
		}
		set
		{
			GetOrCreatePoco().VolumeId = value;
		}
	}

	public virtual IClientSetSeasonStateConfig Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ClientSetSeasonState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ClientSetSeasonState_SetValue());
	}

	public static ClientSetSeasonState Create(Aki.TDConfigMgr.Action.Fb.ClientSetSeasonState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientSetSeasonState
		{
			FbInstance = instance
		};
	}

	public static ClientSetSeasonState CreateFromSetValue(ClientSetSeasonState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientSetSeasonState
		{
			PocoInterface = value
		};
	}

	public ClientSetSeasonState_SetValue ToSetValue()
	{
		return new ClientSetSeasonState_SetValue
		{
			VolumeId = VolumeId,
			Config = Config
		};
	}
}
