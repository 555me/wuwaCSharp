using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILeisureInteractType
{
	protected Aki.TDConfigMgr.Action.Fb.ILeisureInteractType? FbInstance;

	protected ILeisureInteractType_SetValue? PocoInterface;

	public virtual ELeisureInteract Type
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

	private ILeisureInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILeisureInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILeisureInteractType_SetValue());
	}

	public static ILeisureInteractType Create(Aki.TDConfigMgr.Action.Fb.ILeisureInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILeisureInteractType
		{
			FbInstance = instance
		};
	}

	public static ILeisureInteractType CreateFromSetValue(ILeisureInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILeisureInteractType
		{
			PocoInterface = value
		};
	}

	public ILeisureInteractType_SetValue ToSetValue()
	{
		return new ILeisureInteractType_SetValue
		{
			Type = Type
		};
	}
}
