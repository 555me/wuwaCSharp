using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayPlayerRoleMontage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayPlayerRoleMontage? FbInstance;

	protected PlayPlayerRoleMontage_SetValue? PocoInterface;

	public virtual IPlayerRoleMontageControl Config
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

	private PlayPlayerRoleMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new PlayPlayerRoleMontage_SetValue());
	}

	public static PlayPlayerRoleMontage Create(Aki.TDConfigMgr.Action.Fb.PlayPlayerRoleMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayPlayerRoleMontage
		{
			FbInstance = instance
		};
	}

	public static PlayPlayerRoleMontage CreateFromSetValue(PlayPlayerRoleMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayPlayerRoleMontage
		{
			PocoInterface = value
		};
	}

	public PlayPlayerRoleMontage_SetValue ToSetValue()
	{
		return new PlayPlayerRoleMontage_SetValue
		{
			Config = Config
		};
	}
}
