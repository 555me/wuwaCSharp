using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractPointInteraction
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractPointInteraction? FbInstance;

	protected IInteractPointInteraction_SetValue? PocoInterface;

	public virtual EInteractPointInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractPointInteractionType.Drag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractPointInteraction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractPointInteraction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPointInteraction_SetValue());
	}

	public static IInteractPointInteraction Create(Aki.TDConfigMgr.Action.Fb.IInteractPointInteraction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPointInteraction
		{
			FbInstance = instance
		};
	}

	public static IInteractPointInteraction CreateFromSetValue(IInteractPointInteraction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPointInteraction
		{
			PocoInterface = value
		};
	}

	public IInteractPointInteraction_SetValue ToSetValue()
	{
		return new IInteractPointInteraction_SetValue
		{
			Type = Type
		};
	}
}
