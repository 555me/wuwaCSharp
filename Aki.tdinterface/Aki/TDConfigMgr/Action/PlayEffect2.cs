using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayEffect2 : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayEffect2? FbInstance;

	protected PlayEffect2_SetValue? PocoInterface;

	public virtual EEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private PlayEffect2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayEffect2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayEffect2_SetValue());
	}

	public static PlayEffect2 Create(Aki.TDConfigMgr.Action.Fb.PlayEffect2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayEffect2
		{
			FbInstance = instance
		};
	}

	public static PlayEffect2 CreateFromSetValue(PlayEffect2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayEffect2
		{
			PocoInterface = value
		};
	}

	public PlayEffect2_SetValue ToSetValue()
	{
		return new PlayEffect2_SetValue
		{
			Type = Type,
			Path = Path
		};
	}
}
