using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveNpcGroupPerform : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveNpcGroupPerform? FbInstance;

	protected RemoveNpcGroupPerform_SetValue? PocoInterface;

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

	private RemoveNpcGroupPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveNpcGroupPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveNpcGroupPerform_SetValue());
	}

	public static RemoveNpcGroupPerform Create(Aki.TDConfigMgr.Action.Fb.RemoveNpcGroupPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveNpcGroupPerform
		{
			FbInstance = instance
		};
	}

	public static RemoveNpcGroupPerform CreateFromSetValue(RemoveNpcGroupPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveNpcGroupPerform
		{
			PocoInterface = value
		};
	}

	public RemoveNpcGroupPerform_SetValue ToSetValue()
	{
		return new RemoveNpcGroupPerform_SetValue
		{
			Key = Key
		};
	}
}
