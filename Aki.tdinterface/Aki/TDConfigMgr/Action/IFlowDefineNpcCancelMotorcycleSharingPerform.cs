using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcCancelMotorcycleSharingPerform : IFlowDefineNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcCancelMotorcycleSharingPerform? FbInstance;

	protected new IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue? PocoInterface;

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

	private IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcCancelMotorcycleSharingPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue());
	}

	public static IFlowDefineNpcCancelMotorcycleSharingPerform Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcCancelMotorcycleSharingPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcCancelMotorcycleSharingPerform
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcCancelMotorcycleSharingPerform CreateFromSetValue(IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcCancelMotorcycleSharingPerform
		{
			PocoInterface = value
		};
	}

	public new IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue ToSetValue()
	{
		return new IFlowDefineNpcCancelMotorcycleSharingPerform_SetValue
		{
			Type = Type,
			Key = Key
		};
	}
}
