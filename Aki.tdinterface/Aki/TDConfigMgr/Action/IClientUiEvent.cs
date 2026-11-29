using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientUiEvent : IClientEventTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientUiEvent? FbInstance;

	protected new IClientUiEvent_SetValue? PocoInterface;

	public override EClientEventTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventTarget.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IClientEventUi Ui
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ui;
			}
			return PocoInterface?.Ui;
		}
		set
		{
			GetOrCreatePoco().Ui = value;
		}
	}

	private IClientUiEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientUiEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientUiEvent_SetValue());
	}

	public static IClientUiEvent Create(Aki.TDConfigMgr.Action.Fb.IClientUiEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientUiEvent
		{
			FbInstance = instance
		};
	}

	public static IClientUiEvent CreateFromSetValue(IClientUiEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientUiEvent
		{
			PocoInterface = value
		};
	}

	public new IClientUiEvent_SetValue ToSetValue()
	{
		return new IClientUiEvent_SetValue
		{
			Type = Type,
			Ui = Ui
		};
	}
}
