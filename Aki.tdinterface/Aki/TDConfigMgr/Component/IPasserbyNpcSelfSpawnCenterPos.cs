using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSelfSpawnCenterPos : IPasserbyNpcSpawnCenterPosBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSelfSpawnCenterPos? FbInstance;

	protected new IPasserbyNpcSelfSpawnCenterPos_SetValue? PocoInterface;

	public override EPasserbyNpcSpawnCenterPosType Type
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

	private IPasserbyNpcSelfSpawnCenterPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSelfSpawnCenterPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSelfSpawnCenterPos_SetValue());
	}

	public static IPasserbyNpcSelfSpawnCenterPos Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSelfSpawnCenterPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSelfSpawnCenterPos
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSelfSpawnCenterPos CreateFromSetValue(IPasserbyNpcSelfSpawnCenterPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSelfSpawnCenterPos
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcSelfSpawnCenterPos_SetValue ToSetValue()
	{
		return new IPasserbyNpcSelfSpawnCenterPos_SetValue
		{
			Type = Type
		};
	}
}
