using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDelayRemoveType
{
	protected Aki.TDConfigMgr.Action.Fb.IDelayRemoveType? FbInstance;

	protected IDelayRemoveType_SetValue? PocoInterface;

	public virtual EDelayRemoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDelayRemoveType.DelayRemoveAfterSkillFinish;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDelayRemoveType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDelayRemoveType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDelayRemoveType_SetValue());
	}

	public static IDelayRemoveType Create(Aki.TDConfigMgr.Action.Fb.IDelayRemoveType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDelayRemoveType
		{
			FbInstance = instance
		};
	}

	public static IDelayRemoveType CreateFromSetValue(IDelayRemoveType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDelayRemoveType
		{
			PocoInterface = value
		};
	}

	public IDelayRemoveType_SetValue ToSetValue()
	{
		return new IDelayRemoveType_SetValue
		{
			Type = Type
		};
	}
}
