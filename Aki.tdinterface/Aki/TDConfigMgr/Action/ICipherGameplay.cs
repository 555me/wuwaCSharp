using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICipherGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ICipherGameplay? FbInstance;

	protected new ICipherGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string CipherId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CipherId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CipherId;
		}
		set
		{
			GetOrCreatePoco().CipherId = value;
		}
	}

	private ICipherGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICipherGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICipherGameplay_SetValue());
	}

	public static ICipherGameplay Create(Aki.TDConfigMgr.Action.Fb.ICipherGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICipherGameplay
		{
			FbInstance = instance
		};
	}

	public static ICipherGameplay CreateFromSetValue(ICipherGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICipherGameplay
		{
			PocoInterface = value
		};
	}

	public new ICipherGameplay_SetValue ToSetValue()
	{
		return new ICipherGameplay_SetValue
		{
			Type = Type,
			CipherId = CipherId
		};
	}
}
