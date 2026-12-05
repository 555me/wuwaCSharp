using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemoveScreenEffect : IRemoveEffectBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemoveScreenEffect? FbInstance;

	protected new IRemoveScreenEffect_SetValue? PocoInterface;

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

	private IRemoveScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemoveScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemoveScreenEffect_SetValue());
	}

	public static IRemoveScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IRemoveScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemoveScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IRemoveScreenEffect CreateFromSetValue(IRemoveScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemoveScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IRemoveScreenEffect_SetValue ToSetValue()
	{
		return new IRemoveScreenEffect_SetValue
		{
			Type = Type,
			Path = Path
		};
	}
}
