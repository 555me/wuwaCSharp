using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicSpawnMonsterConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicSpawnMonsterConfig Instance;

	private Aki.TDConfigMgr.Component.ISpawnMonsterCompleteCondition _CompleteConditionCache;

	private bool _CompleteConditionInited;

	private ISpawnMonsterPreDependOnPreceding? _PreConditionCache;

	private bool _PreConditionInited;

	private IRandomPoolChoose? _MonsterChooseTypeCache;

	private bool _MonsterChooseTypeInited;

	private ISpawnMonsterPoint? _PointChooseTypeCache;

	private bool _PointChooseTypeInited;

	public virtual int Id => Instance.Id;

	public virtual float DelayTime => Instance.DelayTime;

	public virtual Aki.TDConfigMgr.Component.ISpawnMonsterCompleteCondition CompleteCondition
	{
		get
		{
			if (_CompleteConditionInited)
			{
				return _CompleteConditionCache;
			}
			_CompleteConditionInited = true;
			_CompleteConditionCache = ComponentReadHelper.ReadIDynamicSpawnMonsterConfig_CompleteCondition(Instance);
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

	public virtual float? Interval
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Interval;
		}
	}

	public virtual IRandomPoolChoose MonsterChooseType
	{
		get
		{
			if (_MonsterChooseTypeInited)
			{
				return _MonsterChooseTypeCache;
			}
			_MonsterChooseTypeInited = true;
			_MonsterChooseTypeCache = IRandomPoolChoose.Create(Instance.MonsterChooseType);
			return _MonsterChooseTypeCache;
		}
	}

	public virtual ISpawnMonsterPoint PointChooseType
	{
		get
		{
			if (_PointChooseTypeInited)
			{
				return _PointChooseTypeCache;
			}
			_PointChooseTypeInited = true;
			_PointChooseTypeCache = ISpawnMonsterPoint.Create(Instance.PointChooseType);
			return _PointChooseTypeCache;
		}
	}

	public static IDynamicSpawnMonsterConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicSpawnMonsterConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicSpawnMonsterConfig
		{
			Instance = instance.Value
		};
	}
}
