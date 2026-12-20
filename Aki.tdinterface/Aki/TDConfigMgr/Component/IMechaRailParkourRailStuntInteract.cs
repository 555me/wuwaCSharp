using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaRailParkourRailStuntInteract : IMechaRailParkourInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechaRailParkourRailStuntInteract? FbInstance;

	protected new IMechaRailParkourRailStuntInteract_SetValue? PocoInterface;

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

	public virtual int? NewRailEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NewRailEntityId;
			}
			return PocoInterface?.NewRailEntityId;
		}
		set
		{
			GetOrCreatePoco().NewRailEntityId = value;
		}
	}

	private IMechaRailParkourRailStuntInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourRailStuntInteract_SetValue());
	}

	public static IMechaRailParkourRailStuntInteract Create(Aki.TDConfigMgr.Component.Fb.IMechaRailParkourRailStuntInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourRailStuntInteract
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourRailStuntInteract CreateFromSetValue(IMechaRailParkourRailStuntInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourRailStuntInteract
		{
			PocoInterface = value
		};
	}

	public new IMechaRailParkourRailStuntInteract_SetValue ToSetValue()
	{
		return new IMechaRailParkourRailStuntInteract_SetValue
		{
			Type = Type,
			NewRailEntityId = NewRailEntityId
		};
	}
}
