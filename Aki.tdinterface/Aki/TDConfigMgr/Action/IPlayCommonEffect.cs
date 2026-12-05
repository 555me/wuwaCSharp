using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayCommonEffect : PlayEffect2
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayCommonEffect? FbInstance;

	protected new IPlayCommonEffect_SetValue? PocoInterface;

	public override EEffectType Type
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

	public override string Path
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

	public virtual float? DestroyTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DestroyTime;
			}
			return PocoInterface?.DestroyTime;
		}
		set
		{
			GetOrCreatePoco().DestroyTime = value;
		}
	}

	public virtual bool? PlayEffectEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayEffectEnd;
			}
			return PocoInterface?.PlayEffectEnd;
		}
		set
		{
			GetOrCreatePoco().PlayEffectEnd = value;
		}
	}

	private IPlayCommonEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayCommonEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayCommonEffect_SetValue());
	}

	public static IPlayCommonEffect Create(Aki.TDConfigMgr.Action.Fb.IPlayCommonEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayCommonEffect
		{
			FbInstance = instance
		};
	}

	public static IPlayCommonEffect CreateFromSetValue(IPlayCommonEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayCommonEffect
		{
			PocoInterface = value
		};
	}

	public new IPlayCommonEffect_SetValue ToSetValue()
	{
		return new IPlayCommonEffect_SetValue
		{
			Type = Type,
			Path = Path,
			Pos2 = Pos2,
			DestroyTime = DestroyTime,
			PlayEffectEnd = PlayEffectEnd
		};
	}
}
