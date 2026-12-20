using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaRailParkourAttackDestroyInteract : IMechaRailParkourInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechaRailParkourAttackDestroyInteract? FbInstance;

	protected new IMechaRailParkourAttackDestroyInteract_SetValue? PocoInterface;

	public override EMechaRailParkourInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechaRailParkourInteractType.Swing;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechaRailParkourAttackDestroyInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourAttackDestroyInteract_SetValue());
	}

	public static IMechaRailParkourAttackDestroyInteract Create(Aki.TDConfigMgr.Component.Fb.IMechaRailParkourAttackDestroyInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourAttackDestroyInteract
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourAttackDestroyInteract CreateFromSetValue(IMechaRailParkourAttackDestroyInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourAttackDestroyInteract
		{
			PocoInterface = value
		};
	}

	public new IMechaRailParkourAttackDestroyInteract_SetValue ToSetValue()
	{
		return new IMechaRailParkourAttackDestroyInteract_SetValue
		{
			Type = Type
		};
	}
}
