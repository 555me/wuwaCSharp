using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcMotorcycleSharingPerform : IFlowDefineNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcMotorcycleSharingPerform? FbInstance;

	protected new IFlowDefineNpcMotorcycleSharingPerform_SetValue? PocoInterface;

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

	private IFlowDefineNpcMotorcycleSharingPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcMotorcycleSharingPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcMotorcycleSharingPerform_SetValue());
	}

	public static IFlowDefineNpcMotorcycleSharingPerform Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcMotorcycleSharingPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcMotorcycleSharingPerform
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcMotorcycleSharingPerform CreateFromSetValue(IFlowDefineNpcMotorcycleSharingPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcMotorcycleSharingPerform
		{
			PocoInterface = value
		};
	}

	public new IFlowDefineNpcMotorcycleSharingPerform_SetValue ToSetValue()
	{
		return new IFlowDefineNpcMotorcycleSharingPerform_SetValue
		{
			Type = Type,
			Key = Key
		};
	}
}
