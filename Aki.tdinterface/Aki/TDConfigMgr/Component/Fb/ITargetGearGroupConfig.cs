using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITargetGearGroupConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupConfig Instance;

	private List<int> _EntitysCache;

	private bool _EntitysInited;

	private Aki.TDConfigMgr.Component.ITargetGearGroupSuccessContdion _SuccessConditionCache;

	private bool _SuccessConditionInited;

	private List<Aki.TDConfigMgr.Component.ITargetGearGroupFailureCondition> _FailureConditionsCache;

	private bool _FailureConditionsInited;

	private List<ICheckGearHit>? _CheckGearsCache;

	private bool _CheckGearsInited;

	private Aki.TDConfigMgr.Component.IGroupFinishConfig _FinishConfigCache;

	private bool _FinishConfigInited;

	public virtual List<int> Entitys
	{
		get
		{
			if (_EntitysInited)
			{
				return _EntitysCache;
			}
			_EntitysInited = true;
			int entitysLength = Instance.EntitysLength;
			_EntitysCache = new List<int>(entitysLength);
			for (int i = 0; i < entitysLength; i++)
			{
				_EntitysCache.Add(Instance.Entitys(i));
			}
			return _EntitysCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.ITargetGearGroupSuccessContdion SuccessCondition
	{
		get
		{
			if (_SuccessConditionInited)
			{
				return _SuccessConditionCache;
			}
			_SuccessConditionInited = true;
			_SuccessConditionCache = ComponentReadHelper.ReadITargetGearGroupConfig_SuccessCondition(Instance);
			return _SuccessConditionCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Component.ITargetGearGroupFailureCondition> FailureConditions
	{
		get
		{
			if (_FailureConditionsInited)
			{
				return _FailureConditionsCache;
			}
			_FailureConditionsInited = true;
			_FailureConditionsCache = ComponentReadHelper.ReadITargetGearGroupConfig_FailureConditions(Instance);
			return _FailureConditionsCache;
		}
	}

	public virtual List<ICheckGearHit>? CheckGears
	{
		get
		{
			if (_CheckGearsInited)
			{
				return _CheckGearsCache;
			}
			_CheckGearsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int checkGearsLength = Instance.CheckGearsLength;
			_CheckGearsCache = new List<ICheckGearHit>(checkGearsLength);
			for (int i = 0; i < checkGearsLength; i++)
			{
				_CheckGearsCache.Add(ICheckGearHit.Create(Instance.CheckGears(i)));
			}
			return _CheckGearsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IGroupFinishConfig FinishConfig
	{
		get
		{
			if (_FinishConfigInited)
			{
				return _FinishConfigCache;
			}
			_FinishConfigInited = true;
			_FinishConfigCache = ComponentReadHelper.ReadITargetGearGroupConfig_FinishConfig(Instance);
			return _FinishConfigCache;
		}
	}

	public static ITargetGearGroupConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetGearGroupConfig
		{
			Instance = instance.Value
		};
	}
}
