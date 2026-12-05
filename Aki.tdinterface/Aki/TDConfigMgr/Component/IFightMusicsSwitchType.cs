using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFightMusicsSwitchType
{
	protected Aki.TDConfigMgr.Component.Fb.IFightMusicsSwitchType? FbInstance;

	protected IFightMusicsSwitchType_SetValue? PocoInterface;

	public virtual EFightMusicsSwitchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFightMusicsSwitchType.SwitchByTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFightMusicsSwitchType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFightMusicsSwitchType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFightMusicsSwitchType_SetValue());
	}

	public static IFightMusicsSwitchType Create(Aki.TDConfigMgr.Component.Fb.IFightMusicsSwitchType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFightMusicsSwitchType
		{
			FbInstance = instance
		};
	}

	public static IFightMusicsSwitchType CreateFromSetValue(IFightMusicsSwitchType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFightMusicsSwitchType
		{
			PocoInterface = value
		};
	}

	public IFightMusicsSwitchType_SetValue ToSetValue()
	{
		return new IFightMusicsSwitchType_SetValue
		{
			Type = Type
		};
	}
}
