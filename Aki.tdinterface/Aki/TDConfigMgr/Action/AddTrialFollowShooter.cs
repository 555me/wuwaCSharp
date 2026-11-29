using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddTrialFollowShooter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddTrialFollowShooter? FbInstance;

	protected AddTrialFollowShooter_SetValue? PocoInterface;

	private IActiveRange _ActiveRangeCache;

	private bool _ActiveRangeInited;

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

	public virtual IActiveRange ActiveRange
	{
		get
		{
			if (_ActiveRangeInited)
			{
				return _ActiveRangeCache;
			}
			_ActiveRangeInited = true;
			if (FbInstance != null)
			{
				_ActiveRangeCache = IActiveRange.Create(FbInstance.ActiveRange);
			}
			else
			{
				_ActiveRangeCache = PocoInterface?.ActiveRange;
			}
			return _ActiveRangeCache;
		}
		set
		{
			GetOrCreatePoco().ActiveRange = value;
			_ActiveRangeInited = false;
		}
	}

	private AddTrialFollowShooter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddTrialFollowShooter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddTrialFollowShooter_SetValue());
	}

	public static AddTrialFollowShooter Create(Aki.TDConfigMgr.Action.Fb.AddTrialFollowShooter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddTrialFollowShooter
		{
			FbInstance = instance
		};
	}

	public static AddTrialFollowShooter CreateFromSetValue(AddTrialFollowShooter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddTrialFollowShooter
		{
			PocoInterface = value
		};
	}

	public AddTrialFollowShooter_SetValue ToSetValue()
	{
		return new AddTrialFollowShooter_SetValue
		{
			Id = Id,
			ActiveRange = ActiveRange
		};
	}
}
