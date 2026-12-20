using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaRailParkourInteractType
{
	protected Aki.TDConfigMgr.Component.Fb.IMechaRailParkourInteractType? FbInstance;

	protected IMechaRailParkourInteractType_SetValue? PocoInterface;

	public virtual EMechaRailParkourInteractType Type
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

	private IMechaRailParkourInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourInteractType_SetValue());
	}

	public static IMechaRailParkourInteractType Create(Aki.TDConfigMgr.Component.Fb.IMechaRailParkourInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourInteractType
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourInteractType CreateFromSetValue(IMechaRailParkourInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourInteractType
		{
			PocoInterface = value
		};
	}

	public IMechaRailParkourInteractType_SetValue ToSetValue()
	{
		return new IMechaRailParkourInteractType_SetValue
		{
			Type = Type
		};
	}
}
