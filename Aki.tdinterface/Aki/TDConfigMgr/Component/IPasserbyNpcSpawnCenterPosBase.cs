using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSpawnCenterPosBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnCenterPosBase? FbInstance;

	protected IPasserbyNpcSpawnCenterPosBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcSpawnCenterPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcSpawnCenterPosType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcSpawnCenterPosBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSpawnCenterPosBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSpawnCenterPosBase_SetValue());
	}

	public static IPasserbyNpcSpawnCenterPosBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnCenterPosBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCenterPosBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSpawnCenterPosBase CreateFromSetValue(IPasserbyNpcSpawnCenterPosBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCenterPosBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcSpawnCenterPosBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcSpawnCenterPosBase_SetValue
		{
			Type = Type
		};
	}
}
