using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcLeisureInteractType
{
	protected Aki.TDConfigMgr.Action.Fb.INpcLeisureInteractType? FbInstance;

	protected INpcLeisureInteractType_SetValue? PocoInterface;

	public virtual ENpcLeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? KeepState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepState;
			}
			return PocoInterface?.KeepState;
		}
		set
		{
			GetOrCreatePoco().KeepState = value;
		}
	}

	private INpcLeisureInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcLeisureInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcLeisureInteractType_SetValue());
	}

	public static INpcLeisureInteractType Create(Aki.TDConfigMgr.Action.Fb.INpcLeisureInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcLeisureInteractType
		{
			FbInstance = instance
		};
	}

	public static INpcLeisureInteractType CreateFromSetValue(INpcLeisureInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcLeisureInteractType
		{
			PocoInterface = value
		};
	}

	public INpcLeisureInteractType_SetValue ToSetValue()
	{
		return new INpcLeisureInteractType_SetValue
		{
			Type = Type,
			KeepState = KeepState
		};
	}
}
