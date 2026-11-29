using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillSearchTargetCfg
{
	protected Aki.TDConfigMgr.Component.Fb.IExploreSkillSearchTargetCfg? FbInstance;

	protected IExploreSkillSearchTargetCfg_SetValue? PocoInterface;

	public virtual EExploreSkillSearchTargetCfg Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillSearchTargetCfg.AngleWeight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExploreSkillSearchTargetCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillSearchTargetCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillSearchTargetCfg_SetValue());
	}

	public static IExploreSkillSearchTargetCfg Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillSearchTargetCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillSearchTargetCfg
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillSearchTargetCfg CreateFromSetValue(IExploreSkillSearchTargetCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillSearchTargetCfg
		{
			PocoInterface = value
		};
	}

	public IExploreSkillSearchTargetCfg_SetValue ToSetValue()
	{
		return new IExploreSkillSearchTargetCfg_SetValue
		{
			Type = Type
		};
	}
}
