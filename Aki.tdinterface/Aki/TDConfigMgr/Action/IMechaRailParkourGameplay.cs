using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechaRailParkourGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechaRailParkourGameplay? FbInstance;

	protected new IMechaRailParkourGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RailEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RailEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RailEntityId;
		}
		set
		{
			GetOrCreatePoco().RailEntityId = value;
		}
	}

	public virtual string SlidePerformDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlidePerformDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SlidePerformDaPath;
		}
		set
		{
			GetOrCreatePoco().SlidePerformDaPath = value;
		}
	}

	public virtual List<int> RailEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RailEntityIds;
			}
			return PocoInterface?.RailEntityIds;
		}
		set
		{
			GetOrCreatePoco().RailEntityIds = value;
		}
	}

	private IMechaRailParkourGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechaRailParkourGameplay_SetValue());
	}

	public static IMechaRailParkourGameplay Create(Aki.TDConfigMgr.Action.Fb.IMechaRailParkourGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaRailParkourGameplay
		{
			FbInstance = instance
		};
	}

	public static IMechaRailParkourGameplay CreateFromSetValue(IMechaRailParkourGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaRailParkourGameplay
		{
			PocoInterface = value
		};
	}

	public new IMechaRailParkourGameplay_SetValue ToSetValue()
	{
		return new IMechaRailParkourGameplay_SetValue
		{
			Type = Type,
			RailEntityId = RailEntityId,
			SlidePerformDaPath = SlidePerformDaPath,
			RailEntityIds = RailEntityIds
		};
	}
}
