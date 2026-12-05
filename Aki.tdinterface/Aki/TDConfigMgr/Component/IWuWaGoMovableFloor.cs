using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoMovableFloor : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoMovableFloor? FbInstance;

	protected new IWuWaGoMovableFloor_SetValue? PocoInterface;

	private IWuWaGoGridLinkData _LinkDataCache;

	private bool _LinkDataInited;

	private IWuWaGoGridLinkData _GearLinkDataCache;

	private bool _GearLinkDataInited;

	private List<IWuWaGoMovableGridStatePos> _MoveDataCache;

	private bool _MoveDataInited;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IWuWaGoGridLinkData LinkData
	{
		get
		{
			if (_LinkDataInited)
			{
				return _LinkDataCache;
			}
			_LinkDataInited = true;
			if (FbInstance != null)
			{
				_LinkDataCache = IWuWaGoGridLinkData.Create(FbInstance.LinkData);
			}
			else
			{
				_LinkDataCache = PocoInterface?.LinkData;
			}
			return _LinkDataCache;
		}
		set
		{
			GetOrCreatePoco().LinkData = value;
			_LinkDataInited = false;
		}
	}

	public virtual IWuWaGoGridLinkData? GearLinkData
	{
		get
		{
			if (_GearLinkDataInited)
			{
				return _GearLinkDataCache;
			}
			_GearLinkDataInited = true;
			if (FbInstance != null)
			{
				_GearLinkDataCache = IWuWaGoGridLinkData.Create(FbInstance.GearLinkData);
			}
			else
			{
				_GearLinkDataCache = PocoInterface?.GearLinkData;
			}
			return _GearLinkDataCache;
		}
		set
		{
			GetOrCreatePoco().GearLinkData = value;
			_GearLinkDataInited = false;
		}
	}

	public virtual List<IWuWaGoMovableGridStatePos> MoveData
	{
		get
		{
			if (_MoveDataInited)
			{
				return _MoveDataCache;
			}
			_MoveDataInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWuWaGoMovableGridStatePos> moveData = FbInstance.MoveData;
				if (moveData != null)
				{
					_MoveDataCache = new List<IWuWaGoMovableGridStatePos>(moveData.Count);
					for (int i = 0; i < moveData.Count; i++)
					{
						_MoveDataCache.Add(IWuWaGoMovableGridStatePos.Create(moveData[i]));
					}
				}
			}
			else
			{
				_MoveDataCache = PocoInterface?.MoveData;
			}
			return _MoveDataCache;
		}
		set
		{
			GetOrCreatePoco().MoveData = value;
			_MoveDataInited = false;
		}
	}

	private IWuWaGoMovableFloor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoMovableFloor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoMovableFloor_SetValue());
	}

	public static IWuWaGoMovableFloor Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoMovableFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoMovableFloor
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoMovableFloor CreateFromSetValue(IWuWaGoMovableFloor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoMovableFloor
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoMovableFloor_SetValue ToSetValue()
	{
		return new IWuWaGoMovableFloor_SetValue
		{
			Type = Type,
			LinkData = LinkData,
			GearLinkData = GearLinkData,
			MoveData = MoveData
		};
	}
}
