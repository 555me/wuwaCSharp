using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTrialActivities : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTrialActivities? FbInstance;

	protected new IRoleTrialActivities_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleTrialActivities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTrialActivities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTrialActivities_SetValue());
	}

	public static IRoleTrialActivities Create(Aki.TDConfigMgr.Quest.Fb.IRoleTrialActivities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTrialActivities
		{
			FbInstance = instance
		};
	}

	public static IRoleTrialActivities CreateFromSetValue(IRoleTrialActivities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTrialActivities
		{
			PocoInterface = value
		};
	}

	public new IRoleTrialActivities_SetValue ToSetValue()
	{
		return new IRoleTrialActivities_SetValue
		{
			Type = Type
		};
	}
}
