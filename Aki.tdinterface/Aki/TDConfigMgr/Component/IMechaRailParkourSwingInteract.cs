using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaRailParkourSwingInteract : IMechaRailParkourInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechaRailParkourSwingInteract? FbInstance;

	protected new IMechaRailParkourSwingInteract_SetValue? PocoInterface;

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

	private IMechaRailParkourSwingInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourSwingInteract_SetValue());
	}

	public static IMechaRailParkourSwingInteract Create(Aki.TDConfigMgr.Component.Fb.IMechaRailParkourSwingInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourSwingInteract
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourSwingInteract CreateFromSetValue(IMechaRailParkourSwingInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourSwingInteract
		{
			PocoInterface = value
		};
	}

	public new IMechaRailParkourSwingInteract_SetValue ToSetValue()
	{
		return new IMechaRailParkourSwingInteract_SetValue
		{
			Type = Type,
			NewRailEntityId = NewRailEntityId
		};
	}
}
