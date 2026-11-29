using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOverrideLookAtType
{
	protected Aki.TDConfigMgr.Action.Fb.IOverrideLookAtType? FbInstance;

	protected IOverrideLookAtType_SetValue? PocoInterface;

	public virtual EOverrideLookAtType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOverrideLookAtType.CheckFlowLookAt;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IOverrideLookAtType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOverrideLookAtType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOverrideLookAtType_SetValue());
	}

	public static IOverrideLookAtType Create(Aki.TDConfigMgr.Action.Fb.IOverrideLookAtType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOverrideLookAtType
		{
			FbInstance = instance
		};
	}

	public static IOverrideLookAtType CreateFromSetValue(IOverrideLookAtType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOverrideLookAtType
		{
			PocoInterface = value
		};
	}

	public IOverrideLookAtType_SetValue ToSetValue()
	{
		return new IOverrideLookAtType_SetValue
		{
			Type = Type
		};
	}
}
