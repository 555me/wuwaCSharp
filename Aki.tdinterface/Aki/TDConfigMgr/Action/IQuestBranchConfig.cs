using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQuestBranchConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IQuestBranchConfig? FbInstance;

	protected IQuestBranchConfig_SetValue? PocoInterface;

	public virtual bool? EnableAnimation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableAnimation;
			}
			return PocoInterface?.EnableAnimation;
		}
		set
		{
			GetOrCreatePoco().EnableAnimation = value;
		}
	}

	private IQuestBranchConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestBranchConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestBranchConfig_SetValue());
	}

	public static IQuestBranchConfig Create(Aki.TDConfigMgr.Action.Fb.IQuestBranchConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestBranchConfig
		{
			FbInstance = instance
		};
	}

	public static IQuestBranchConfig CreateFromSetValue(IQuestBranchConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestBranchConfig
		{
			PocoInterface = value
		};
	}

	public IQuestBranchConfig_SetValue ToSetValue()
	{
		return new IQuestBranchConfig_SetValue
		{
			EnableAnimation = EnableAnimation
		};
	}
}
