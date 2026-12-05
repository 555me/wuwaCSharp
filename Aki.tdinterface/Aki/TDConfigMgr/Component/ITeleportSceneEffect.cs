using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITeleportSceneEffect
{
	protected Aki.TDConfigMgr.Component.Fb.ITeleportSceneEffect? FbInstance;

	protected ITeleportSceneEffect_SetValue? PocoInterface;

	public virtual string? WorldEffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WorldEffectPath;
			}
			return PocoInterface?.WorldEffectPath;
		}
		set
		{
			GetOrCreatePoco().WorldEffectPath = value;
		}
	}

	public virtual string? ScreenEffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenEffectPath;
			}
			return PocoInterface?.ScreenEffectPath;
		}
		set
		{
			GetOrCreatePoco().ScreenEffectPath = value;
		}
	}

	private ITeleportSceneEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportSceneEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportSceneEffect_SetValue());
	}

	public static ITeleportSceneEffect Create(Aki.TDConfigMgr.Component.Fb.ITeleportSceneEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportSceneEffect
		{
			FbInstance = instance
		};
	}

	public static ITeleportSceneEffect CreateFromSetValue(ITeleportSceneEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportSceneEffect
		{
			PocoInterface = value
		};
	}

	public ITeleportSceneEffect_SetValue ToSetValue()
	{
		return new ITeleportSceneEffect_SetValue
		{
			WorldEffectPath = WorldEffectPath,
			ScreenEffectPath = ScreenEffectPath
		};
	}
}
