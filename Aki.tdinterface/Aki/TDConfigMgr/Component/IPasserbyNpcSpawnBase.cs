using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSpawnBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnBase? FbInstance;

	protected IPasserbyNpcSpawnBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcSpawnType Type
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

	public virtual int MaxSpawnCount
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

	public virtual int? MinDistance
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

	private IPasserbyNpcSpawnBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSpawnBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSpawnBase_SetValue());
	}

	public static IPasserbyNpcSpawnBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSpawnBase CreateFromSetValue(IPasserbyNpcSpawnBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcSpawnBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcSpawnBase_SetValue
		{
			Type = Type,
			MaxSpawnCount = MaxSpawnCount,
			MinDistance = MinDistance
		};
	}
}
