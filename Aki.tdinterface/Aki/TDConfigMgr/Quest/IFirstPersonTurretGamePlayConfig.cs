using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFirstPersonTurretGamePlayConfig : ISpecialGamePlayConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFirstPersonTurretGamePlayConfig? FbInstance;

	protected new IFirstPersonTurretGamePlayConfig_SetValue? PocoInterface;

	public override ESpecialGamePlayConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFirstPersonTurretGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFirstPersonTurretGamePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFirstPersonTurretGamePlayConfig_SetValue());
	}

	public static IFirstPersonTurretGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.IFirstPersonTurretGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFirstPersonTurretGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static IFirstPersonTurretGamePlayConfig CreateFromSetValue(IFirstPersonTurretGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFirstPersonTurretGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public new IFirstPersonTurretGamePlayConfig_SetValue ToSetValue()
	{
		return new IFirstPersonTurretGamePlayConfig_SetValue
		{
			Type = Type
		};
	}
}
