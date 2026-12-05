using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetNpcGroupPerform : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetNpcGroupPerform? FbInstance;

	protected SetNpcGroupPerform_SetValue? PocoInterface;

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

	public virtual ISetNpcGroupPerformType PerformType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformType;
			}
			return PocoInterface?.PerformType;
		}
		set
		{
			GetOrCreatePoco().PerformType = value;
		}
	}

	public virtual bool? IsWaitActionFinish
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsWaitActionFinish;
			}
			return PocoInterface?.IsWaitActionFinish;
		}
		set
		{
			GetOrCreatePoco().IsWaitActionFinish = value;
		}
	}

	private SetNpcGroupPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetNpcGroupPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetNpcGroupPerform_SetValue());
	}

	public static SetNpcGroupPerform Create(Aki.TDConfigMgr.Action.Fb.SetNpcGroupPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetNpcGroupPerform
		{
			FbInstance = instance
		};
	}

	public static SetNpcGroupPerform CreateFromSetValue(SetNpcGroupPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetNpcGroupPerform
		{
			PocoInterface = value
		};
	}

	public SetNpcGroupPerform_SetValue ToSetValue()
	{
		return new SetNpcGroupPerform_SetValue
		{
			Key = Key,
			PerformType = PerformType,
			IsWaitActionFinish = IsWaitActionFinish
		};
	}
}
