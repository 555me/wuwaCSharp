using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayMapMusic : IAkEventMapType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayMapMusic? FbInstance;

	protected new IPlayMapMusic_SetValue? PocoInterface;

	public override EAkEventMap Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventMap.PlayMapMusic;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayMapMusic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayMapMusic_SetValue());
	}

	public static IPlayMapMusic Create(Aki.TDConfigMgr.Action.Fb.IPlayMapMusic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayMapMusic
		{
			FbInstance = instance
		};
	}

	public static IPlayMapMusic CreateFromSetValue(IPlayMapMusic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayMapMusic
		{
			PocoInterface = value
		};
	}

	public new IPlayMapMusic_SetValue ToSetValue()
	{
		return new IPlayMapMusic_SetValue
		{
			Type = Type
		};
	}
}
