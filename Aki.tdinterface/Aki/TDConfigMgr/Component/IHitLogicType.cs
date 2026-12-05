using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicType
{
	protected Aki.TDConfigMgr.Component.Fb.IHitLogicType? FbInstance;

	protected IHitLogicType_SetValue? PocoInterface;

	public virtual EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHitLogicType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicType_SetValue());
	}

	public static IHitLogicType Create(Aki.TDConfigMgr.Component.Fb.IHitLogicType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicType
		{
			FbInstance = instance
		};
	}

	public static IHitLogicType CreateFromSetValue(IHitLogicType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicType
		{
			PocoInterface = value
		};
	}

	public IHitLogicType_SetValue ToSetValue()
	{
		return new IHitLogicType_SetValue
		{
			Type = Type
		};
	}
}
