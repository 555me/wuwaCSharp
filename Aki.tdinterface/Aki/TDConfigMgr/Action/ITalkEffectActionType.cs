using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkEffectActionType
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkEffectActionType? FbInstance;

	protected ITalkEffectActionType_SetValue? PocoInterface;

	public virtual ETalkEffectActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkEffectActionType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkEffectActionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkEffectActionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkEffectActionType_SetValue());
	}

	public static ITalkEffectActionType Create(Aki.TDConfigMgr.Action.Fb.ITalkEffectActionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkEffectActionType
		{
			FbInstance = instance
		};
	}

	public static ITalkEffectActionType CreateFromSetValue(ITalkEffectActionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkEffectActionType
		{
			PocoInterface = value
		};
	}

	public ITalkEffectActionType_SetValue ToSetValue()
	{
		return new ITalkEffectActionType_SetValue
		{
			Type = Type
		};
	}
}
