using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ResumeSystemRewardPopup : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResumeSystemRewardPopup? FbInstance;

	protected ResumeSystemRewardPopup_SetValue? PocoInterface;

	private IResumeGiantDeliveryRewardPopup _SystemTypeCache;

	private bool _SystemTypeInited;

	public virtual IResumeGiantDeliveryRewardPopup SystemType
	{
		get
		{
			if (_SystemTypeInited)
			{
				return _SystemTypeCache;
			}
			_SystemTypeInited = true;
			if (FbInstance != null)
			{
				_SystemTypeCache = IResumeGiantDeliveryRewardPopup.Create(FbInstance.SystemType);
			}
			else
			{
				_SystemTypeCache = PocoInterface?.SystemType;
			}
			return _SystemTypeCache;
		}
		set
		{
			GetOrCreatePoco().SystemType = value;
			_SystemTypeInited = false;
		}
	}

	private ResumeSystemRewardPopup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResumeSystemRewardPopup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResumeSystemRewardPopup_SetValue());
	}

	public static ResumeSystemRewardPopup Create(Aki.TDConfigMgr.Action.Fb.ResumeSystemRewardPopup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResumeSystemRewardPopup
		{
			FbInstance = instance
		};
	}

	public static ResumeSystemRewardPopup CreateFromSetValue(ResumeSystemRewardPopup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResumeSystemRewardPopup
		{
			PocoInterface = value
		};
	}

	public ResumeSystemRewardPopup_SetValue ToSetValue()
	{
		return new ResumeSystemRewardPopup_SetValue
		{
			SystemType = SystemType
		};
	}
}
