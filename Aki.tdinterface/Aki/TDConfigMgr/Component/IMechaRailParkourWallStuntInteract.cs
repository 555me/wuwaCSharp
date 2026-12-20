using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaRailParkourWallStuntInteract : IMechaRailParkourInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechaRailParkourWallStuntInteract? FbInstance;

	protected new IMechaRailParkourWallStuntInteract_SetValue? PocoInterface;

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

	private IMechaRailParkourWallStuntInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourWallStuntInteract_SetValue());
	}

	public static IMechaRailParkourWallStuntInteract Create(Aki.TDConfigMgr.Component.Fb.IMechaRailParkourWallStuntInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourWallStuntInteract
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourWallStuntInteract CreateFromSetValue(IMechaRailParkourWallStuntInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourWallStuntInteract
		{
			PocoInterface = value
		};
	}

	public new IMechaRailParkourWallStuntInteract_SetValue ToSetValue()
	{
		return new IMechaRailParkourWallStuntInteract_SetValue
		{
			Type = Type,
			NewRailEntityId = NewRailEntityId
		};
	}
}
