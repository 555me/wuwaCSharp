using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithEffect : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithEffect? FbInstance;

	protected new ITeleportTransitionWithEffect_SetValue? PocoInterface;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string EffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectDaPath;
		}
		set
		{
			GetOrCreatePoco().EffectDaPath = value;
		}
	}

	private ITeleportTransitionWithEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithEffect_SetValue());
	}

	public static ITeleportTransitionWithEffect Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithEffect
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithEffect CreateFromSetValue(ITeleportTransitionWithEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithEffect
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithEffect_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithEffect_SetValue
		{
			Type = Type,
			EffectDaPath = EffectDaPath
		};
	}
}
