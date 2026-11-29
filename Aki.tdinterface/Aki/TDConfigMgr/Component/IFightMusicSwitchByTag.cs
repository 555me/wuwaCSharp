using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFightMusicSwitchByTag
{
	protected Aki.TDConfigMgr.Component.Fb.IFightMusicSwitchByTag? FbInstance;

	protected IFightMusicSwitchByTag_SetValue? PocoInterface;

	public virtual string FightMusic
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FightMusic;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FightMusic;
		}
		set
		{
			GetOrCreatePoco().FightMusic = value;
		}
	}

	public virtual string? ActivateTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActivateTag;
			}
			return PocoInterface?.ActivateTag;
		}
		set
		{
			GetOrCreatePoco().ActivateTag = value;
		}
	}

	private IFightMusicSwitchByTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFightMusicSwitchByTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFightMusicSwitchByTag_SetValue());
	}

	public static IFightMusicSwitchByTag Create(Aki.TDConfigMgr.Component.Fb.IFightMusicSwitchByTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFightMusicSwitchByTag
		{
			FbInstance = instance
		};
	}

	public static IFightMusicSwitchByTag CreateFromSetValue(IFightMusicSwitchByTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFightMusicSwitchByTag
		{
			PocoInterface = value
		};
	}

	public IFightMusicSwitchByTag_SetValue ToSetValue()
	{
		return new IFightMusicSwitchByTag_SetValue
		{
			FightMusic = FightMusic,
			ActivateTag = ActivateTag
		};
	}
}
