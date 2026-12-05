using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcSupportedWalkingPerform : IFlowDefineNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcSupportedWalkingPerform? FbInstance;

	protected new IFlowDefineNpcSupportedWalkingPerform_SetValue? PocoInterface;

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

	private IFlowDefineNpcSupportedWalkingPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcSupportedWalkingPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcSupportedWalkingPerform_SetValue());
	}

	public static IFlowDefineNpcSupportedWalkingPerform Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcSupportedWalkingPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcSupportedWalkingPerform
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcSupportedWalkingPerform CreateFromSetValue(IFlowDefineNpcSupportedWalkingPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcSupportedWalkingPerform
		{
			PocoInterface = value
		};
	}

	public new IFlowDefineNpcSupportedWalkingPerform_SetValue ToSetValue()
	{
		return new IFlowDefineNpcSupportedWalkingPerform_SetValue
		{
			Type = Type,
			Key = Key
		};
	}
}
