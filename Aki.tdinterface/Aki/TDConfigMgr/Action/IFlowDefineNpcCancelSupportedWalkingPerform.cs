using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcCancelSupportedWalkingPerform : IFlowDefineNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcCancelSupportedWalkingPerform? FbInstance;

	protected new IFlowDefineNpcCancelSupportedWalkingPerform_SetValue? PocoInterface;

	public override ENpcGroupPerformType Type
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

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	private IFlowDefineNpcCancelSupportedWalkingPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcCancelSupportedWalkingPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcCancelSupportedWalkingPerform_SetValue());
	}

	public static IFlowDefineNpcCancelSupportedWalkingPerform Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcCancelSupportedWalkingPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcCancelSupportedWalkingPerform
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcCancelSupportedWalkingPerform CreateFromSetValue(IFlowDefineNpcCancelSupportedWalkingPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcCancelSupportedWalkingPerform
		{
			PocoInterface = value
		};
	}

	public new IFlowDefineNpcCancelSupportedWalkingPerform_SetValue ToSetValue()
	{
		return new IFlowDefineNpcCancelSupportedWalkingPerform_SetValue
		{
			Type = Type,
			Key = Key
		};
	}
}
