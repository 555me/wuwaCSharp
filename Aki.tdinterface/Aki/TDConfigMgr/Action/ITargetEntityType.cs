using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITargetEntityType
{
	protected Aki.TDConfigMgr.Action.Fb.ITargetEntityType? FbInstance;

	protected ITargetEntityType_SetValue? PocoInterface;

	public virtual ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITargetEntityType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITargetEntityType_SetValue());
	}

	public static ITargetEntityType Create(Aki.TDConfigMgr.Action.Fb.ITargetEntityType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetEntityType
		{
			FbInstance = instance
		};
	}

	public static ITargetEntityType CreateFromSetValue(ITargetEntityType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetEntityType
		{
			PocoInterface = value
		};
	}

	public ITargetEntityType_SetValue ToSetValue()
	{
		return new ITargetEntityType_SetValue
		{
			Type = Type
		};
	}
}
