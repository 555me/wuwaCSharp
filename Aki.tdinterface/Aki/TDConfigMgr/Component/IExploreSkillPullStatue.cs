using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillPullStatue : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillPullStatue? FbInstance;

	protected new IExploreSkillPullStatue_SetValue? PocoInterface;

	private ICategoryMatchingCondition _ConditionCache;

	private bool _ConditionInited;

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

	public virtual ICategoryMatchingCondition Condition
	{
		get
		{
			if (_ConditionInited)
			{
				return _ConditionCache;
			}
			_ConditionInited = true;
			if (FbInstance != null)
			{
				_ConditionCache = ICategoryMatchingCondition.Create(FbInstance.Condition);
			}
			else
			{
				_ConditionCache = PocoInterface?.Condition;
			}
			return _ConditionCache;
		}
		set
		{
			GetOrCreatePoco().Condition = value;
			_ConditionInited = false;
		}
	}

	public virtual int StatueInteractPointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StatueInteractPointId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StatueInteractPointId;
		}
		set
		{
			GetOrCreatePoco().StatueInteractPointId = value;
		}
	}

	private IExploreSkillPullStatue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillPullStatue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillPullStatue_SetValue());
	}

	public static IExploreSkillPullStatue Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillPullStatue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillPullStatue
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillPullStatue CreateFromSetValue(IExploreSkillPullStatue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillPullStatue
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillPullStatue_SetValue ToSetValue()
	{
		return new IExploreSkillPullStatue_SetValue
		{
			Type = Type,
			Condition = Condition,
			StatueInteractPointId = StatueInteractPointId
		};
	}
}
