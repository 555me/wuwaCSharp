using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class PathDrivenActorSpawnerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.PathDrivenActorSpawnerComponent? FbInstance;

	protected new PathDrivenActorSpawnerComponent_SetValue? PocoInterface;

	private IIntervalSplineSpawn _SpawnRuleCache;

	private bool _SpawnRuleInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IIntervalSplineSpawn SpawnRule
	{
		get
		{
			if (_SpawnRuleInited)
			{
				return _SpawnRuleCache;
			}
			_SpawnRuleInited = true;
			if (FbInstance != null)
			{
				_SpawnRuleCache = IIntervalSplineSpawn.Create(FbInstance.SpawnRule);
			}
			else
			{
				_SpawnRuleCache = PocoInterface?.SpawnRule;
			}
			return _SpawnRuleCache;
		}
		set
		{
			GetOrCreatePoco().SpawnRule = value;
			_SpawnRuleInited = false;
		}
	}

	public virtual ITargetEntityType? Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private PathDrivenActorSpawnerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PathDrivenActorSpawnerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PathDrivenActorSpawnerComponent_SetValue());
	}

	public static PathDrivenActorSpawnerComponent Create(Aki.TDConfigMgr.Component.Fb.PathDrivenActorSpawnerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PathDrivenActorSpawnerComponent
		{
			FbInstance = instance
		};
	}

	public static PathDrivenActorSpawnerComponent CreateFromSetValue(PathDrivenActorSpawnerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PathDrivenActorSpawnerComponent
		{
			PocoInterface = value
		};
	}

	public new PathDrivenActorSpawnerComponent_SetValue ToSetValue()
	{
		return new PathDrivenActorSpawnerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SpawnRule = SpawnRule,
			Target = Target
		};
	}
}
