using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActionFunctionalConfigItem
{
	protected Aki.TDConfigMgr.Action.Fb.IActionFunctionalConfigItem? FbInstance;

	protected IActionFunctionalConfigItem_SetValue? PocoInterface;

	public virtual EOnlineParticipateRule? OnlineParticipateRule
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlineParticipateRule;
			}
			return PocoInterface?.OnlineParticipateRule;
		}
		set
		{
			GetOrCreatePoco().OnlineParticipateRule = value;
		}
	}

	public virtual bool? IsDetectScreenOccupation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDetectScreenOccupation;
			}
			return PocoInterface?.IsDetectScreenOccupation;
		}
		set
		{
			GetOrCreatePoco().IsDetectScreenOccupation = value;
		}
	}

	public virtual bool? IsWithResultOnly
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsWithResultOnly;
			}
			return PocoInterface?.IsWithResultOnly;
		}
		set
		{
			GetOrCreatePoco().IsWithResultOnly = value;
		}
	}

	public virtual bool? IsOperatePlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOperatePlayer;
			}
			return PocoInterface?.IsOperatePlayer;
		}
		set
		{
			GetOrCreatePoco().IsOperatePlayer = value;
		}
	}

	private IActionFunctionalConfigItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActionFunctionalConfigItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActionFunctionalConfigItem_SetValue());
	}

	public static IActionFunctionalConfigItem Create(Aki.TDConfigMgr.Action.Fb.IActionFunctionalConfigItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActionFunctionalConfigItem
		{
			FbInstance = instance
		};
	}

	public static IActionFunctionalConfigItem CreateFromSetValue(IActionFunctionalConfigItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActionFunctionalConfigItem
		{
			PocoInterface = value
		};
	}

	public IActionFunctionalConfigItem_SetValue ToSetValue()
	{
		return new IActionFunctionalConfigItem_SetValue
		{
			OnlineParticipateRule = OnlineParticipateRule,
			IsDetectScreenOccupation = IsDetectScreenOccupation,
			IsWithResultOnly = IsWithResultOnly,
			IsOperatePlayer = IsOperatePlayer
		};
	}
}
