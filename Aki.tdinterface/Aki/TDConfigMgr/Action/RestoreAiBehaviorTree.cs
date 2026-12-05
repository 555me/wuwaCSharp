using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RestoreAiBehaviorTree : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RestoreAiBehaviorTree? FbInstance;

	protected RestoreAiBehaviorTree_SetValue? PocoInterface;

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	private RestoreAiBehaviorTree_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RestoreAiBehaviorTree 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RestoreAiBehaviorTree_SetValue());
	}

	public static RestoreAiBehaviorTree Create(Aki.TDConfigMgr.Action.Fb.RestoreAiBehaviorTree? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RestoreAiBehaviorTree
		{
			FbInstance = instance
		};
	}

	public static RestoreAiBehaviorTree CreateFromSetValue(RestoreAiBehaviorTree_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RestoreAiBehaviorTree
		{
			PocoInterface = value
		};
	}

	public RestoreAiBehaviorTree_SetValue ToSetValue()
	{
		return new RestoreAiBehaviorTree_SetValue
		{
			Key = Key
		};
	}
}
