using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventUiFlyingFlower : IClientEventUi
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEventUiFlyingFlower? FbInstance;

	protected new IClientEventUiFlyingFlower_SetValue? PocoInterface;

	private IClientEventFlyingFlowerUpdateSubtitle _EventTypeCache;

	private bool _EventTypeInited;

	public override EClientEventUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventUiType.PlayPiano;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IClientEventFlyingFlowerUpdateSubtitle EventType
	{
		get
		{
			if (_EventTypeInited)
			{
				return _EventTypeCache;
			}
			_EventTypeInited = true;
			if (FbInstance != null)
			{
				_EventTypeCache = IClientEventFlyingFlowerUpdateSubtitle.Create(FbInstance.EventType);
			}
			else
			{
				_EventTypeCache = PocoInterface?.EventType;
			}
			return _EventTypeCache;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
			_EventTypeInited = false;
		}
	}

	private IClientEventUiFlyingFlower_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventUiFlyingFlower 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventUiFlyingFlower_SetValue());
	}

	public static IClientEventUiFlyingFlower Create(Aki.TDConfigMgr.Action.Fb.IClientEventUiFlyingFlower? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventUiFlyingFlower
		{
			FbInstance = instance
		};
	}

	public static IClientEventUiFlyingFlower CreateFromSetValue(IClientEventUiFlyingFlower_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventUiFlyingFlower
		{
			PocoInterface = value
		};
	}

	public new IClientEventUiFlyingFlower_SetValue ToSetValue()
	{
		return new IClientEventUiFlyingFlower_SetValue
		{
			Type = Type,
			EventType = EventType
		};
	}
}
