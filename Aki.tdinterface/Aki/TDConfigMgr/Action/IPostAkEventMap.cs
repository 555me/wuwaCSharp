using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPostAkEventMap : IPostAkEventType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPostAkEventMap? FbInstance;

	protected new IPostAkEventMap_SetValue? PocoInterface;

	private IPlayMapMusic _MapEventTypeCache;

	private bool _MapEventTypeInited;

	public override EPostAkEvent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPostAkEvent.Global;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPlayMapMusic MapEventType
	{
		get
		{
			if (_MapEventTypeInited)
			{
				return _MapEventTypeCache;
			}
			_MapEventTypeInited = true;
			if (FbInstance != null)
			{
				_MapEventTypeCache = IPlayMapMusic.Create(FbInstance.MapEventType);
			}
			else
			{
				_MapEventTypeCache = PocoInterface?.MapEventType;
			}
			return _MapEventTypeCache;
		}
		set
		{
			GetOrCreatePoco().MapEventType = value;
			_MapEventTypeInited = false;
		}
	}

	public virtual string AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	private IPostAkEventMap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPostAkEventMap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPostAkEventMap_SetValue());
	}

	public static IPostAkEventMap Create(Aki.TDConfigMgr.Action.Fb.IPostAkEventMap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPostAkEventMap
		{
			FbInstance = instance
		};
	}

	public static IPostAkEventMap CreateFromSetValue(IPostAkEventMap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPostAkEventMap
		{
			PocoInterface = value
		};
	}

	public new IPostAkEventMap_SetValue ToSetValue()
	{
		return new IPostAkEventMap_SetValue
		{
			Type = Type,
			MapEventType = MapEventType,
			AkEvent = AkEvent
		};
	}
}
