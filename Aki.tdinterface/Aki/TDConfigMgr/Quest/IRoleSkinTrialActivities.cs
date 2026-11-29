using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleSkinTrialActivities : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleSkinTrialActivities? FbInstance;

	protected new IRoleSkinTrialActivities_SetValue? PocoInterface;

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

	private IRoleSkinTrialActivities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleSkinTrialActivities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleSkinTrialActivities_SetValue());
	}

	public static IRoleSkinTrialActivities Create(Aki.TDConfigMgr.Quest.Fb.IRoleSkinTrialActivities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleSkinTrialActivities
		{
			FbInstance = instance
		};
	}

	public static IRoleSkinTrialActivities CreateFromSetValue(IRoleSkinTrialActivities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleSkinTrialActivities
		{
			PocoInterface = value
		};
	}

	public new IRoleSkinTrialActivities_SetValue ToSetValue()
	{
		return new IRoleSkinTrialActivities_SetValue
		{
			Type = Type
		};
	}
}
