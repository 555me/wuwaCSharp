using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventFlyingFlowerUpdateSubtitle : IClientEventFlyingFlowerEvent
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEventFlyingFlowerUpdateSubtitle? FbInstance;

	protected new IClientEventFlyingFlowerUpdateSubtitle_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public override EClientEventFlyingFlowerEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventFlyingFlowerEventType.UpdateSubtitle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	private IClientEventFlyingFlowerUpdateSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventFlyingFlowerUpdateSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventFlyingFlowerUpdateSubtitle_SetValue());
	}

	public static IClientEventFlyingFlowerUpdateSubtitle Create(Aki.TDConfigMgr.Action.Fb.IClientEventFlyingFlowerUpdateSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventFlyingFlowerUpdateSubtitle
		{
			FbInstance = instance
		};
	}

	public static IClientEventFlyingFlowerUpdateSubtitle CreateFromSetValue(IClientEventFlyingFlowerUpdateSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventFlyingFlowerUpdateSubtitle
		{
			PocoInterface = value
		};
	}

	public new IClientEventFlyingFlowerUpdateSubtitle_SetValue ToSetValue()
	{
		return new IClientEventFlyingFlowerUpdateSubtitle_SetValue
		{
			Type = Type,
			Flow = Flow
		};
	}
}
