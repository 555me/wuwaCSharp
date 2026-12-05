using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayEffect? FbInstance;

	protected PlayEffect_SetValue? PocoInterface;

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	public virtual IBasePos2 Pos2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pos2;
			}
			return PocoInterface?.Pos2;
		}
		set
		{
			GetOrCreatePoco().Pos2 = value;
		}
	}

	private PlayEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayEffect_SetValue());
	}

	public static PlayEffect Create(Aki.TDConfigMgr.Action.Fb.PlayEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayEffect
		{
			FbInstance = instance
		};
	}

	public static PlayEffect CreateFromSetValue(PlayEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayEffect
		{
			PocoInterface = value
		};
	}

	public PlayEffect_SetValue ToSetValue()
	{
		return new PlayEffect_SetValue
		{
			Path = Path,
			Pos2 = Pos2
		};
	}
}
