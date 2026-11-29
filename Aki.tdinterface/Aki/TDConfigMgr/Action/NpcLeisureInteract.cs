using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class NpcLeisureInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.NpcLeisureInteract? FbInstance;

	protected NpcLeisureInteract_SetValue? PocoInterface;

	public virtual INpcLeisureInteractType Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	private NpcLeisureInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NpcLeisureInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NpcLeisureInteract_SetValue());
	}

	public static NpcLeisureInteract Create(Aki.TDConfigMgr.Action.Fb.NpcLeisureInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NpcLeisureInteract
		{
			FbInstance = instance
		};
	}

	public static NpcLeisureInteract CreateFromSetValue(NpcLeisureInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NpcLeisureInteract
		{
			PocoInterface = value
		};
	}

	public NpcLeisureInteract_SetValue ToSetValue()
	{
		return new NpcLeisureInteract_SetValue
		{
			Option = Option
		};
	}
}
