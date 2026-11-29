using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventUi
{
	protected Aki.TDConfigMgr.Action.Fb.IClientEventUi? FbInstance;

	protected IClientEventUi_SetValue? PocoInterface;

	public virtual EClientEventUiType Type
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

	private IClientEventUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventUi_SetValue());
	}

	public static IClientEventUi Create(Aki.TDConfigMgr.Action.Fb.IClientEventUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventUi
		{
			FbInstance = instance
		};
	}

	public static IClientEventUi CreateFromSetValue(IClientEventUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventUi
		{
			PocoInterface = value
		};
	}

	public IClientEventUi_SetValue ToSetValue()
	{
		return new IClientEventUi_SetValue
		{
			Type = Type
		};
	}
}
