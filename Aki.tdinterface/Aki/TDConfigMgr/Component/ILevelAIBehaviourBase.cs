using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelAIBehaviourBase
{
	protected Aki.TDConfigMgr.Component.Fb.ILevelAIBehaviourBase? FbInstance;

	protected ILevelAIBehaviourBase_SetValue? PocoInterface;

	public virtual ELevelAIBehaviourType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelAIBehaviourType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILevelAIBehaviourBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelAIBehaviourBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelAIBehaviourBase_SetValue());
	}

	public static ILevelAIBehaviourBase Create(Aki.TDConfigMgr.Component.Fb.ILevelAIBehaviourBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelAIBehaviourBase
		{
			FbInstance = instance
		};
	}

	public static ILevelAIBehaviourBase CreateFromSetValue(ILevelAIBehaviourBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelAIBehaviourBase
		{
			PocoInterface = value
		};
	}

	public ILevelAIBehaviourBase_SetValue ToSetValue()
	{
		return new ILevelAIBehaviourBase_SetValue
		{
			Type = Type
		};
	}
}
