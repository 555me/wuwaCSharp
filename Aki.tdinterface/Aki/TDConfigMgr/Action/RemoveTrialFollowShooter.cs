using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveTrialFollowShooter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveTrialFollowShooter? FbInstance;

	protected RemoveTrialFollowShooter_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private RemoveTrialFollowShooter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveTrialFollowShooter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveTrialFollowShooter_SetValue());
	}

	public static RemoveTrialFollowShooter Create(Aki.TDConfigMgr.Action.Fb.RemoveTrialFollowShooter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveTrialFollowShooter
		{
			FbInstance = instance
		};
	}

	public static RemoveTrialFollowShooter CreateFromSetValue(RemoveTrialFollowShooter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveTrialFollowShooter
		{
			PocoInterface = value
		};
	}

	public RemoveTrialFollowShooter_SetValue ToSetValue()
	{
		return new RemoveTrialFollowShooter_SetValue
		{
			Id = Id
		};
	}
}
