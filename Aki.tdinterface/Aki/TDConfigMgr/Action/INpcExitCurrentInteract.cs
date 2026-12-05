using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcExitCurrentInteract : INpcLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcExitCurrentInteract? FbInstance;

	protected new INpcExitCurrentInteract_SetValue? PocoInterface;

	public override ENpcLeisureInteract Type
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

	public override bool? KeepState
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

	private INpcExitCurrentInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcExitCurrentInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcExitCurrentInteract_SetValue());
	}

	public static INpcExitCurrentInteract Create(Aki.TDConfigMgr.Action.Fb.INpcExitCurrentInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcExitCurrentInteract
		{
			FbInstance = instance
		};
	}

	public static INpcExitCurrentInteract CreateFromSetValue(INpcExitCurrentInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcExitCurrentInteract
		{
			PocoInterface = value
		};
	}

	public new INpcExitCurrentInteract_SetValue ToSetValue()
	{
		return new INpcExitCurrentInteract_SetValue
		{
			Type = Type,
			KeepState = KeepState
		};
	}
}
