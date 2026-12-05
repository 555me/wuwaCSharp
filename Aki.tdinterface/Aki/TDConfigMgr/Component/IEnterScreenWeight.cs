using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEnterScreenWeight : IExploreSkillSearchTargetCfg
{
	protected new Aki.TDConfigMgr.Component.Fb.IEnterScreenWeight? FbInstance;

	protected new IEnterScreenWeight_SetValue? PocoInterface;

	public override EExploreSkillSearchTargetCfg Type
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

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	private IEnterScreenWeight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterScreenWeight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterScreenWeight_SetValue());
	}

	public static IEnterScreenWeight Create(Aki.TDConfigMgr.Component.Fb.IEnterScreenWeight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterScreenWeight
		{
			FbInstance = instance
		};
	}

	public static IEnterScreenWeight CreateFromSetValue(IEnterScreenWeight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterScreenWeight
		{
			PocoInterface = value
		};
	}

	public new IEnterScreenWeight_SetValue ToSetValue()
	{
		return new IEnterScreenWeight_SetValue
		{
			Type = Type,
			Weight = Weight
		};
	}
}
