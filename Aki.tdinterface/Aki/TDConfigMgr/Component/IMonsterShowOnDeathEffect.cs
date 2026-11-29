using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterShowOnDeathEffect : IMonsterShowOnDeathConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterShowOnDeathEffect? FbInstance;

	protected new IMonsterShowOnDeathEffect_SetValue? PocoInterface;

	public override EMonsterShowOnDeathType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterShowOnDeathType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EffectId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EffectId;
		}
		set
		{
			GetOrCreatePoco().EffectId = value;
		}
	}

	private IMonsterShowOnDeathEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterShowOnDeathEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterShowOnDeathEffect_SetValue());
	}

	public static IMonsterShowOnDeathEffect Create(Aki.TDConfigMgr.Component.Fb.IMonsterShowOnDeathEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterShowOnDeathEffect
		{
			FbInstance = instance
		};
	}

	public static IMonsterShowOnDeathEffect CreateFromSetValue(IMonsterShowOnDeathEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterShowOnDeathEffect
		{
			PocoInterface = value
		};
	}

	public new IMonsterShowOnDeathEffect_SetValue ToSetValue()
	{
		return new IMonsterShowOnDeathEffect_SetValue
		{
			Type = Type,
			EffectId = EffectId
		};
	}
}
