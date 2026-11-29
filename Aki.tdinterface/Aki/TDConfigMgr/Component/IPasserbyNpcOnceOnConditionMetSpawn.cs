using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcOnceOnConditionMetSpawn : IPasserbyNpcSpawnBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcOnceOnConditionMetSpawn? FbInstance;

	protected new IPasserbyNpcOnceOnConditionMetSpawn_SetValue? PocoInterface;

	private IPasserbyNpcRandomStandGenerate _SpawnPosCache;

	private bool _SpawnPosInited;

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

	public virtual IPasserbyNpcRandomStandGenerate SpawnPos
	{
		get
		{
			if (_SpawnPosInited)
			{
				return _SpawnPosCache;
			}
			_SpawnPosInited = true;
			if (FbInstance != null)
			{
				_SpawnPosCache = IPasserbyNpcRandomStandGenerate.Create(FbInstance.SpawnPos);
			}
			else
			{
				_SpawnPosCache = PocoInterface?.SpawnPos;
			}
			return _SpawnPosCache;
		}
		set
		{
			GetOrCreatePoco().SpawnPos = value;
			_SpawnPosInited = false;
		}
	}

	private IPasserbyNpcOnceOnConditionMetSpawn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcOnceOnConditionMetSpawn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcOnceOnConditionMetSpawn_SetValue());
	}

	public static IPasserbyNpcOnceOnConditionMetSpawn Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcOnceOnConditionMetSpawn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcOnceOnConditionMetSpawn
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcOnceOnConditionMetSpawn CreateFromSetValue(IPasserbyNpcOnceOnConditionMetSpawn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcOnceOnConditionMetSpawn
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcOnceOnConditionMetSpawn_SetValue ToSetValue()
	{
		return new IPasserbyNpcOnceOnConditionMetSpawn_SetValue
		{
			Type = Type,
			MaxSpawnCount = MaxSpawnCount,
			MinDistance = MinDistance,
			SpawnPos = SpawnPos
		};
	}
}
