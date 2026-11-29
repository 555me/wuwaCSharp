using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAngleWeight : IExploreSkillSearchTargetCfg
{
	protected new Aki.TDConfigMgr.Component.Fb.IAngleWeight? FbInstance;

	protected new IAngleWeight_SetValue? PocoInterface;

	private List<IEntityAngleWeight> _AngleWeightCache;

	private bool _AngleWeightInited;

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

	public virtual List<IEntityAngleWeight> AngleWeight
	{
		get
		{
			if (_AngleWeightInited)
			{
				return _AngleWeightCache;
			}
			_AngleWeightInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityAngleWeight> angleWeight = FbInstance.AngleWeight;
				if (angleWeight != null)
				{
					_AngleWeightCache = new List<IEntityAngleWeight>(angleWeight.Count);
					for (int i = 0; i < angleWeight.Count; i++)
					{
						_AngleWeightCache.Add(IEntityAngleWeight.Create(angleWeight[i]));
					}
				}
			}
			else
			{
				_AngleWeightCache = PocoInterface?.AngleWeight;
			}
			return _AngleWeightCache;
		}
		set
		{
			GetOrCreatePoco().AngleWeight = value;
			_AngleWeightInited = false;
		}
	}

	private IAngleWeight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAngleWeight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAngleWeight_SetValue());
	}

	public static IAngleWeight Create(Aki.TDConfigMgr.Component.Fb.IAngleWeight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAngleWeight
		{
			FbInstance = instance
		};
	}

	public static IAngleWeight CreateFromSetValue(IAngleWeight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAngleWeight
		{
			PocoInterface = value
		};
	}

	public new IAngleWeight_SetValue ToSetValue()
	{
		return new IAngleWeight_SetValue
		{
			Type = Type,
			AngleWeight = AngleWeight
		};
	}
}
