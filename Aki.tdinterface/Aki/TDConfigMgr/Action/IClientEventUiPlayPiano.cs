using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventUiPlayPiano : IClientEventUi
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEventUiPlayPiano? FbInstance;

	protected new IClientEventUiPlayPiano_SetValue? PocoInterface;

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

	public virtual IClientEventPianoEvent EventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventType;
			}
			return PocoInterface?.EventType;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
		}
	}

	private IClientEventUiPlayPiano_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventUiPlayPiano 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventUiPlayPiano_SetValue());
	}

	public static IClientEventUiPlayPiano Create(Aki.TDConfigMgr.Action.Fb.IClientEventUiPlayPiano? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventUiPlayPiano
		{
			FbInstance = instance
		};
	}

	public static IClientEventUiPlayPiano CreateFromSetValue(IClientEventUiPlayPiano_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventUiPlayPiano
		{
			PocoInterface = value
		};
	}

	public new IClientEventUiPlayPiano_SetValue ToSetValue()
	{
		return new IClientEventUiPlayPiano_SetValue
		{
			Type = Type,
			EventType = EventType
		};
	}
}
