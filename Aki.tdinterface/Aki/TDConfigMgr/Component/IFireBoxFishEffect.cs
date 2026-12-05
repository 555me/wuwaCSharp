using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFireBoxFishEffect : IGraph3dEffectBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFireBoxFishEffect? FbInstance;

	protected new IFireBoxFishEffect_SetValue? PocoInterface;

	public override EGraph3dEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGraph3dEffectType.FireBoxFish;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
		}
	}

	private IFireBoxFishEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFireBoxFishEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFireBoxFishEffect_SetValue());
	}

	public static IFireBoxFishEffect Create(Aki.TDConfigMgr.Component.Fb.IFireBoxFishEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFireBoxFishEffect
		{
			FbInstance = instance
		};
	}

	public static IFireBoxFishEffect CreateFromSetValue(IFireBoxFishEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFireBoxFishEffect
		{
			PocoInterface = value
		};
	}

	public new IFireBoxFishEffect_SetValue ToSetValue()
	{
		return new IFireBoxFishEffect_SetValue
		{
			Type = Type,
			Effect = Effect
		};
	}
}
