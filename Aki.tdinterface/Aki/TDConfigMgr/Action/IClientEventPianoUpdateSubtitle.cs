using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventPianoUpdateSubtitle : IClientEventPianoEvent
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEventPianoUpdateSubtitle? FbInstance;

	protected new IClientEventPianoUpdateSubtitle_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public override EClientEventPianoEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventPianoEventType.UpdateSubtitle;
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

	public virtual bool DisableMove
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableMove;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DisableMove;
		}
		set
		{
			GetOrCreatePoco().DisableMove = value;
		}
	}

	private IClientEventPianoUpdateSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventPianoUpdateSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventPianoUpdateSubtitle_SetValue());
	}

	public static IClientEventPianoUpdateSubtitle Create(Aki.TDConfigMgr.Action.Fb.IClientEventPianoUpdateSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventPianoUpdateSubtitle
		{
			FbInstance = instance
		};
	}

	public static IClientEventPianoUpdateSubtitle CreateFromSetValue(IClientEventPianoUpdateSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventPianoUpdateSubtitle
		{
			PocoInterface = value
		};
	}

	public new IClientEventPianoUpdateSubtitle_SetValue ToSetValue()
	{
		return new IClientEventPianoUpdateSubtitle_SetValue
		{
			Type = Type,
			Flow = Flow,
			DisableMove = DisableMove
		};
	}
}
