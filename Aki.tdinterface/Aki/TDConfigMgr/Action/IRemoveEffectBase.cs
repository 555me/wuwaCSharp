using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemoveEffectBase
{
	protected Aki.TDConfigMgr.Action.Fb.IRemoveEffectBase? FbInstance;

	protected IRemoveEffectBase_SetValue? PocoInterface;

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

	private IRemoveEffectBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemoveEffectBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemoveEffectBase_SetValue());
	}

	public static IRemoveEffectBase Create(Aki.TDConfigMgr.Action.Fb.IRemoveEffectBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemoveEffectBase
		{
			FbInstance = instance
		};
	}

	public static IRemoveEffectBase CreateFromSetValue(IRemoveEffectBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemoveEffectBase
		{
			PocoInterface = value
		};
	}

	public IRemoveEffectBase_SetValue ToSetValue()
	{
		return new IRemoveEffectBase_SetValue
		{
			Type = Type,
			Path = Path
		};
	}
}
