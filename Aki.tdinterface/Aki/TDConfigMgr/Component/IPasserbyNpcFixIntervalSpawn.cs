using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcFixIntervalSpawn : IPasserbyNpcSpawnBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcFixIntervalSpawn? FbInstance;

	protected new IPasserbyNpcFixIntervalSpawn_SetValue? PocoInterface;

	public override EPasserbyNpcSpawnType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcSpawnType.FixInterval;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int MaxSpawnCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxSpawnCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxSpawnCount;
		}
		set
		{
			GetOrCreatePoco().MaxSpawnCount = value;
		}
	}

	public override int? MinDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinDistance;
			}
			return PocoInterface?.MinDistance;
		}
		set
		{
			GetOrCreatePoco().MinDistance = value;
		}
	}

	public virtual float Interval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Interval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Interval;
		}
		set
		{
			GetOrCreatePoco().Interval = value;
		}
	}

	private IPasserbyNpcFixIntervalSpawn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcFixIntervalSpawn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcFixIntervalSpawn_SetValue());
	}

	public static IPasserbyNpcFixIntervalSpawn Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcFixIntervalSpawn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcFixIntervalSpawn
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcFixIntervalSpawn CreateFromSetValue(IPasserbyNpcFixIntervalSpawn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcFixIntervalSpawn
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcFixIntervalSpawn_SetValue ToSetValue()
	{
		return new IPasserbyNpcFixIntervalSpawn_SetValue
		{
			Type = Type,
			MaxSpawnCount = MaxSpawnCount,
			MinDistance = MinDistance,
			Interval = Interval
		};
	}
}
