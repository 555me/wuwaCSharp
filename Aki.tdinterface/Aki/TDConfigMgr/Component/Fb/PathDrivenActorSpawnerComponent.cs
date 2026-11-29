using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class PathDrivenActorSpawnerComponent : IComponentBase
{
	private IPathDrivenActorSpawnerComponent Instance;

	private IIntervalSplineSpawn? _SpawnRuleCache;

	private bool _SpawnRuleInited;

	private ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IIntervalSplineSpawn SpawnRule
	{
		get
		{
			if (_SpawnRuleInited)
			{
				return _SpawnRuleCache;
			}
			_SpawnRuleInited = true;
			_SpawnRuleCache = IIntervalSplineSpawn.Create(Instance.SpawnRule);
			return _SpawnRuleCache;
		}
	}

	public virtual ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ComponentReadHelper.ReadPathDrivenActorSpawnerComponent_Target(Instance);
			return _TargetCache;
		}
	}

	public static PathDrivenActorSpawnerComponent Create(IPathDrivenActorSpawnerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PathDrivenActorSpawnerComponent
		{
			Instance = instance.Value
		};
	}
}
