using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventPianoSwitchPhase : IClientEventPianoEvent
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEventPianoSwitchPhase? FbInstance;

	protected new IClientEventPianoSwitchPhase_SetValue? PocoInterface;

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

	private IClientEventPianoSwitchPhase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventPianoSwitchPhase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventPianoSwitchPhase_SetValue());
	}

	public static IClientEventPianoSwitchPhase Create(Aki.TDConfigMgr.Action.Fb.IClientEventPianoSwitchPhase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventPianoSwitchPhase
		{
			FbInstance = instance
		};
	}

	public static IClientEventPianoSwitchPhase CreateFromSetValue(IClientEventPianoSwitchPhase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventPianoSwitchPhase
		{
			PocoInterface = value
		};
	}

	public new IClientEventPianoSwitchPhase_SetValue ToSetValue()
	{
		return new IClientEventPianoSwitchPhase_SetValue
		{
			Type = Type
		};
	}
}
