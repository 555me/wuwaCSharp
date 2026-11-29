using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActionConfigItem : IActionFunctionalConfigItem
{
	protected new Aki.TDConfigMgr.Action.Fb.IActionConfigItem? FbInstance;

	protected new IActionConfigItem_SetValue? PocoInterface;

	public override EOnlineParticipateRule? OnlineParticipateRule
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

	public override bool? IsDetectScreenOccupation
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

	public override bool? IsWithResultOnly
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

	public override bool? IsOperatePlayer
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

	public virtual string CnName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CnName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CnName;
		}
		set
		{
			GetOrCreatePoco().CnName = value;
		}
	}

	private IActionConfigItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActionConfigItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActionConfigItem_SetValue());
	}

	public static IActionConfigItem Create(Aki.TDConfigMgr.Action.Fb.IActionConfigItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActionConfigItem
		{
			FbInstance = instance
		};
	}

	public static IActionConfigItem CreateFromSetValue(IActionConfigItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActionConfigItem
		{
			PocoInterface = value
		};
	}

	public new IActionConfigItem_SetValue ToSetValue()
	{
		return new IActionConfigItem_SetValue
		{
			OnlineParticipateRule = OnlineParticipateRule,
			IsDetectScreenOccupation = IsDetectScreenOccupation,
			IsWithResultOnly = IsWithResultOnly,
			IsOperatePlayer = IsOperatePlayer,
			CnName = CnName
		};
	}
}
