using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillLonelyDollPollutant : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillLonelyDollPollutant? FbInstance;

	protected new IExploreSkillLonelyDollPollutant_SetValue? PocoInterface;

	public override EExploreSkillInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExploreSkillLonelyDollPollutant_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillLonelyDollPollutant 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillLonelyDollPollutant_SetValue());
	}

	public static IExploreSkillLonelyDollPollutant Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillLonelyDollPollutant? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillLonelyDollPollutant
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillLonelyDollPollutant CreateFromSetValue(IExploreSkillLonelyDollPollutant_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillLonelyDollPollutant
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillLonelyDollPollutant_SetValue ToSetValue()
	{
		return new IExploreSkillLonelyDollPollutant_SetValue
		{
			Type = Type
		};
	}
}
