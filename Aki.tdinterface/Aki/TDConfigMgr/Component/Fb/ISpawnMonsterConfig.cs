using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterConfig Instance;

	private List<int>? _TargetsToAwakeCache;

	private bool _TargetsToAwakeInited;

	private Aki.TDConfigMgr.Component.ISpawnMonsterCompleteCondition _CompleteConditionCache;

	private bool _CompleteConditionInited;

	private ISpawnMonsterPreDependOnPreceding? _PreConditionCache;

	private bool _PreConditionInited;

	public virtual int Id => Instance.Id;

	public virtual float DelayTime => Instance.DelayTime;

	public virtual List<int>? TargetsToAwake
	{
		get
		{
			if (_TargetsToAwakeInited)
			{
				return _TargetsToAwakeCache;
			}
			_TargetsToAwakeInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int targetsToAwakeLength = Instance.TargetsToAwakeLength;
			_TargetsToAwakeCache = new List<int>(targetsToAwakeLength);
			for (int i = 0; i < targetsToAwakeLength; i++)
			{
				_TargetsToAwakeCache.Add(Instance.TargetsToAwake(i));
			}
			return _TargetsToAwakeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.ISpawnMonsterCompleteCondition CompleteCondition
	{
		get
		{
			if (_CompleteConditionInited)
			{
				return _CompleteConditionCache;
			}
			_CompleteConditionInited = true;
			_CompleteConditionCache = ComponentReadHelper.ReadISpawnMonsterConfig_CompleteCondition(Instance);
			return _CompleteConditionCache;
		}
	}

	public virtual ISpawnMonsterPreDependOnPreceding PreCondition
	{
		get
		{
			if (_PreConditionInited)
			{
				return _PreConditionCache;
			}
			_PreConditionInited = true;
			_PreConditionCache = ISpawnMonsterPreDependOnPreceding.Create(Instance.PreCondition);
			return _PreConditionCache;
		}
	}

	public static ISpawnMonsterConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterConfig
		{
			Instance = instance.Value
		};
	}
}
