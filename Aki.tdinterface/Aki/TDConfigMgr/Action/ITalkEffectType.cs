using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkEffectType
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkEffectType? FbInstance;

	protected ITalkEffectType_SetValue? PocoInterface;

	public virtual ETalkEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkEffectType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkEffectType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkEffectType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkEffectType_SetValue());
	}

	public static ITalkEffectType Create(Aki.TDConfigMgr.Action.Fb.ITalkEffectType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkEffectType
		{
			FbInstance = instance
		};
	}

	public static ITalkEffectType CreateFromSetValue(ITalkEffectType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkEffectType
		{
			PocoInterface = value
		};
	}

	public ITalkEffectType_SetValue ToSetValue()
	{
		return new ITalkEffectType_SetValue
		{
			Type = Type
		};
	}
}
