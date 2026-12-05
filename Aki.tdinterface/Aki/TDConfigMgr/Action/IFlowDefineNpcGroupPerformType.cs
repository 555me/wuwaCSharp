using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcGroupPerformType
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcGroupPerformType? FbInstance;

	protected IFlowDefineNpcGroupPerformType_SetValue? PocoInterface;

	public virtual ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFlowDefineNpcGroupPerformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcGroupPerformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcGroupPerformType_SetValue());
	}

	public static IFlowDefineNpcGroupPerformType Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcGroupPerformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcGroupPerformType
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcGroupPerformType CreateFromSetValue(IFlowDefineNpcGroupPerformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcGroupPerformType
		{
			PocoInterface = value
		};
	}

	public IFlowDefineNpcGroupPerformType_SetValue ToSetValue()
	{
		return new IFlowDefineNpcGroupPerformType_SetValue
		{
			Type = Type
		};
	}
}
