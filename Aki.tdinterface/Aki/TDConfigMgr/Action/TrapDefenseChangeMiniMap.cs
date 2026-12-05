using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TrapDefenseChangeMiniMap : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TrapDefenseChangeMiniMap? FbInstance;

	protected TrapDefenseChangeMiniMap_SetValue? PocoInterface;

	public virtual int MiniMapId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiniMapId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MiniMapId;
		}
		set
		{
			GetOrCreatePoco().MiniMapId = value;
		}
	}

	private TrapDefenseChangeMiniMap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TrapDefenseChangeMiniMap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TrapDefenseChangeMiniMap_SetValue());
	}

	public static TrapDefenseChangeMiniMap Create(Aki.TDConfigMgr.Action.Fb.TrapDefenseChangeMiniMap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TrapDefenseChangeMiniMap
		{
			FbInstance = instance
		};
	}

	public static TrapDefenseChangeMiniMap CreateFromSetValue(TrapDefenseChangeMiniMap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TrapDefenseChangeMiniMap
		{
			PocoInterface = value
		};
	}

	public TrapDefenseChangeMiniMap_SetValue ToSetValue()
	{
		return new TrapDefenseChangeMiniMap_SetValue
		{
			MiniMapId = MiniMapId
		};
	}
}
