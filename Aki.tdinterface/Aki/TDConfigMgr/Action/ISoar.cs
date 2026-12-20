using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISoar : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISoar? FbInstance;

	protected new ISoar_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISoar_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISoar_SetValue());
	}

	public static ISoar Create(Aki.TDConfigMgr.Action.Fb.ISoar? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISoar
		{
			FbInstance = instance
		};
	}

	public static ISoar CreateFromSetValue(ISoar_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISoar
		{
			PocoInterface = value
		};
	}

	public new ISoar_SetValue ToSetValue()
	{
		return new ISoar_SetValue
		{
			Type = Type
		};
	}
}
