using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventPianoEvent
{
	protected Aki.TDConfigMgr.Action.Fb.IClientEventPianoEvent? FbInstance;

	protected IClientEventPianoEvent_SetValue? PocoInterface;

	public virtual EClientEventPianoEventType Type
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

	private IClientEventPianoEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventPianoEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventPianoEvent_SetValue());
	}

	public static IClientEventPianoEvent Create(Aki.TDConfigMgr.Action.Fb.IClientEventPianoEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventPianoEvent
		{
			FbInstance = instance
		};
	}

	public static IClientEventPianoEvent CreateFromSetValue(IClientEventPianoEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventPianoEvent
		{
			PocoInterface = value
		};
	}

	public IClientEventPianoEvent_SetValue ToSetValue()
	{
		return new IClientEventPianoEvent_SetValue
		{
			Type = Type
		};
	}
}
