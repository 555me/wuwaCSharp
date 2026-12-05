using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayScreenEffect : PlayEffect2
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayScreenEffect? FbInstance;

	protected new IPlayScreenEffect_SetValue? PocoInterface;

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

	public virtual string? BindSubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindSubScreenKey;
			}
			return PocoInterface?.BindSubScreenKey;
		}
		set
		{
			GetOrCreatePoco().BindSubScreenKey = value;
		}
	}

	private IPlayScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayScreenEffect_SetValue());
	}

	public static IPlayScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IPlayScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IPlayScreenEffect CreateFromSetValue(IPlayScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IPlayScreenEffect_SetValue ToSetValue()
	{
		return new IPlayScreenEffect_SetValue
		{
			Type = Type,
			Path = Path,
			DestroyTime = DestroyTime,
			BindSubScreenKey = BindSubScreenKey
		};
	}
}
