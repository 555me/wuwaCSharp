using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGetOffMotorcycleInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGetOffMotorcycleInteract? FbInstance;

	protected new IGetOffMotorcycleInteract_SetValue? PocoInterface;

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

	private IGetOffMotorcycleInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IGetOffMotorcycleInteract_SetValue());
	}

	public static IGetOffMotorcycleInteract Create(Aki.TDConfigMgr.Action.Fb.IGetOffMotorcycleInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGetOffMotorcycleInteract
		{
			FbInstance = instance
		};
	}

	public static IGetOffMotorcycleInteract CreateFromSetValue(IGetOffMotorcycleInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGetOffMotorcycleInteract
		{
			PocoInterface = value
		};
	}

	public new IGetOffMotorcycleInteract_SetValue ToSetValue()
	{
		return new IGetOffMotorcycleInteract_SetValue
		{
			Type = Type
		};
	}
}
