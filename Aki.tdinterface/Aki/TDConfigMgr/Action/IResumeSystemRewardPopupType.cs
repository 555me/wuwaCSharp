using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResumeSystemRewardPopupType
{
	protected Aki.TDConfigMgr.Action.Fb.IResumeSystemRewardPopupType? FbInstance;

	protected IResumeSystemRewardPopupType_SetValue? PocoInterface;

	public virtual ESystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemType.Shop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResumeSystemRewardPopupType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResumeSystemRewardPopupType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResumeSystemRewardPopupType_SetValue());
	}

	public static IResumeSystemRewardPopupType Create(Aki.TDConfigMgr.Action.Fb.IResumeSystemRewardPopupType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResumeSystemRewardPopupType
		{
			FbInstance = instance
		};
	}

	public static IResumeSystemRewardPopupType CreateFromSetValue(IResumeSystemRewardPopupType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResumeSystemRewardPopupType
		{
			PocoInterface = value
		};
	}

	public IResumeSystemRewardPopupType_SetValue ToSetValue()
	{
		return new IResumeSystemRewardPopupType_SetValue
		{
			Type = Type
		};
	}
}
